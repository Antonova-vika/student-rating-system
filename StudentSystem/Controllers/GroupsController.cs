using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;
using static StudentSystem.DTOs.StudentRatingDto;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GroupsController : ControllerBase
{
    private readonly IBaseRepository<Group> _repository;
    private readonly AppDbContext _context;

    public GroupsController(IBaseRepository<Group> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<GroupResponseDto>>> GetAll()
    {
        try
        {
            // Вариант 1: Простой запрос без Include
            var result = await _context.groups
                .Where(g => g.DeletedAt == null) // Верните фильтр когда заработает
                .Select(g => new GroupResponseDto
                {
                    ID_group = g.ID_group,
                    Name = g.Name,
                    FacultyName = _context.faculty
                        .Where(f => f.ID_faculty == g.ID_faculty)
                        .Select(f => f.Name)
                        .FirstOrDefault() ?? $"Факультет {g.ID_faculty}",
                    CourseNumber = _context.courses
                        .Where(c => c.ID_course == g.ID_course)
                        .Select(c => c.Number)
                        .FirstOrDefault() ?? $"Курс {g.ID_course}",
                    StudentsCount = _context.students
                        .Count(s => s.ID_group == g.ID_group && s.DeletedAt == null)
                })
                .OrderBy(g => g.ID_group)
                .ToListAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            // Логируем полную ошибку
          

            // Альтернативный вариант - получить хотя бы базовые данные
            var fallbackResult = await _context.groups
                .Where(g => g.DeletedAt == null)
                .Select(g => new
                {
                    g.ID_group,
                    g.Name,
                    g.ID_faculty,
                    g.ID_course
                })
                .ToListAsync();

            var simpleResult = fallbackResult.Select(g => new GroupResponseDto
            {
                ID_group = g.ID_group,
                Name = g.Name,
                FacultyName = $"Факультет {g.ID_faculty}",
                CourseNumber = $"Курс {g.ID_course}",
                StudentsCount = 0
            }).ToList();

            return Ok(simpleResult);
        }
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<GroupResponseDto>> GetById(int id)
    {
        var group = await _context.groups
            .Where(g => g.DeletedAt == null)
            .Include(g => g.Faculty)
            .Include(g => g.Course)
            .Include(g => g.Students)
            .FirstOrDefaultAsync(g => g.ID_group == id);

        if (group == null) return NotFound();
        return Ok(MapToDto(group));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<GroupResponseDto>> Create(GroupCreateDto createDto)
    {
        var group = new Group
        {
            ID_faculty = createDto.ID_faculty,
            ID_course = createDto.ID_course,
            Name = createDto.Name
        };

        var created = await _repository.CreateAsync(group);
        return CreatedAtAction(nameof(GetById), new { id = created.ID_group }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<GroupResponseDto>> Update(int id, GroupCreateDto updateDto)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group == null) return NotFound();

        group.ID_faculty = updateDto.ID_faculty;
        group.ID_course = updateDto.ID_course;
        group.Name = updateDto.Name;

        var updated = await _repository.UpdateAsync(group);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Group soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Group restored successfully" });
    }

    [HttpGet("deleted")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetDeleted()
    {
        var deleted = await _repository.GetDeletedAsync();
        return Ok(deleted.Select(MapToDto));
    }

    [HttpDelete("hard/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> HardDelete(int id)
    {
        var result = await _repository.HardDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Group permanently deleted successfully" });
    }

    [HttpGet("{studentId}/group-rating")]
    [AllowAnonymous]
    public async Task<ActionResult<GroupRatingResponseDto>> GetGroupRating(int studentId)
    {
        try
        {
            
            var student = await _context.students
                .Include(s => s.Group)
                .ThenInclude(g => g.Faculty)
                .FirstOrDefaultAsync(s => s.ID_student == studentId);

            if (student == null)
                return NotFound($"Студент с ID {studentId} не найден");

            if (student.Group == null)
                return BadRequest($"У студента {student.FullName} не указана группа");

           
            var groupStudents = await _context.students
                .Where(s => s.ID_group == student.Group.ID_group)
                .ToListAsync();

            
            var studentIds = groupStudents.Select(s => s.ID_student).ToList();

           
            var grades = await _context.grades
                .Where(g => studentIds.Contains(g.ID_student))
                .ToListAsync();

            
            var ratings = new List<StudentRatingDto>();

            foreach (var groupStudent in groupStudents)
            {
                var studentGrades = grades
                    .Where(g => g.ID_student == groupStudent.ID_student)
                    .ToList();

                var averageGrade = studentGrades.Any()
                    ? Math.Round(studentGrades.Average(g => g.Score), 2)
                    : 0;

                ratings.Add(new StudentRatingDto
                {
                    StudentId = groupStudent.ID_student,
                    FullName = groupStudent.FullName,
                    Initials = GetInitials(groupStudent.FullName),
                    AverageGrade = averageGrade,
                    TotalGrades = studentGrades.Count,
                    GroupName = student.Group.Name
                });
            }

            var sortedRatings = ratings
                .OrderByDescending(r => r.AverageGrade)
                .ThenBy(r => r.FullName)
                .ToList();

            for (int i = 0; i < sortedRatings.Count; i++)
            {
                sortedRatings[i].Position = i + 1;
            }


            var response = new GroupRatingResponseDto
            {
                GroupName = student.Group.Name,
                FacultyName = student.Group.Faculty?.Name ?? "Не указано",
                TotalStudents = groupStudents.Count,
                GeneratedAt = DateTime.Now,
                Ratings = sortedRatings
            };

            return Ok(response);
        }
        catch (Exception ex)
        {
            //_logger.LogError(ex, "Ошибка при расчете рейтинга группы");
            return StatusCode(500, "Внутренняя ошибка сервера");
        }
    }


    private string GetInitials(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return "Н/Д";

        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length >= 3)
            return $"{parts[0][0]}{parts[1][0]}{parts[2][0]}".ToUpper();
        else if (parts.Length == 2)
            return $"{parts[0][0]}{parts[1][0]}".ToUpper();
        else
            return parts[0].Length >= 3
                ? parts[0].Substring(0, 3).ToUpper()
                : parts[0].ToUpper();
    }
    [HttpGet("{id}/students")]
    [AllowAnonymous]
    public async Task<ActionResult> GetStudents(int id)
    {
        var group = await _context.groups
            .Where(g => g.DeletedAt == null)
            .Include(g => g.Students.Where(s => s.DeletedAt == null))
            .FirstOrDefaultAsync(g => g.ID_group == id);

        if (group == null) return NotFound();

        var students = group.Students.Select(s => new
        {
            s.ID_student,
            s.LastName,
            s.FirstName,
            s.MiddleName,
            s.Email,
            s.CreatedBy,
            s.CreatedAt
        });

        return Ok(students);
    }

    [HttpGet("by-faculty/{facultyId}")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult> GetByFaculty(int facultyId)
    {
        var groups = await _context.groups
            .Where(g => g.DeletedAt == null && g.ID_faculty == facultyId)
            .Include(g => g.Course)
            .Include(g => g.Students.Where(s => s.DeletedAt == null))
            .Select(g => new
            {
                g.ID_group,
                g.Name,
                Course = g.Course.Number,
                StudentsCount = g.Students.Count,
                g.CreatedBy,
                g.CreatedAt
            })
            .ToListAsync();

        return Ok(groups);
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var group = await _repository.GetByIdAsync(id);
        if (group == null) return NotFound();

        return Ok(new
        {
            group.ID_group,
            group.CreatedBy,
            group.CreatedAt,
            group.UpdatedBy,
            group.UpdatedAt,
            group.DeletedAt
        });
    }



    private GroupResponseDto MapToDto(Group group)
    {
        return new GroupResponseDto
        {
            ID_group = group.ID_group,
            Name = group.Name,
            FacultyName = group.Faculty?.Name ?? "Unknown",
            CourseNumber = group.Course?.Number ?? "Unknown",
            StudentsCount = group.Students?.Count(s => s.DeletedAt == null) ?? 0
        };
    }
}