using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;
using System.Text;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class SubjectsController : ControllerBase
{
    private readonly IBaseRepository<Subject> _repository;
    private readonly AppDbContext _context;

    public SubjectsController(IBaseRepository<Subject> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<SubjectResponseDto>>> GetAll()
    {
        // Если в контексте нет явной связи Subject -> Faculty и Subject -> Course,
        // нужно использовать ручные JOIN

        var subjects = await _context.subjects
            .Where(s => s.DeletedAt == null)
            .Join(_context.faculty,
                s => s.ID_faculty,
                f => f.ID_faculty,
                (s, f) => new { Subject = s, Faculty = f })
            .Join(_context.courses,
                sj => sj.Subject.ID_course,
                c => c.ID_course,
                (sj, c) => new
                {
                    sj.Subject,
                    sj.Faculty,
                    Course = c
                })
            .Select(scf => new SubjectResponseDto
            {
                ID_subject = scf.Subject.ID_subject,
                Name = scf.Subject.Name, // Используйте правильное имя свойства
                FacultyName = scf.Faculty.Name,
                CourseNumber = scf.Course.Number.ToString(),
                GroupId = scf.Subject.ID_group // Добавляем ID группы
            })
            .ToListAsync();

        return Ok(subjects);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<SubjectResponseDto>> GetById(int id)
    {
        var subject = await _context.subjects
            .Where(s => s.DeletedAt == null)
            .Include(s => s.Faculty)
            .Include(s => s.Course)
            .Include(s => s.TeacherSubjects)
            .ThenInclude(ts => ts.Teacher)
            .FirstOrDefaultAsync(s => s.ID_subject == id);

        if (subject == null) return NotFound();
        return Ok(MapToDto(subject));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<SubjectResponseDto>> Create([FromBody] SubjectCreateDto createDto)
    {
        try
        {
            // Проверяем, нет ли ID в DTO
            var properties = createDto.GetType().GetProperties();
            foreach (var prop in properties)
            {
                if (prop.Name.Contains("ID_subject", StringComparison.OrdinalIgnoreCase) ||
                    prop.Name.Contains("Id_subject", StringComparison.OrdinalIgnoreCase))
                {
                    var value = prop.GetValue(createDto);
                    if (value != null && Convert.ToInt32(value) != 0)
                    {
                        // Если фронтенд прислал ID, игнорируем его
                        prop.SetValue(createDto, 0);
                    }
                }
            }

            var subject = new Subject
            {
                // ID_subject НЕ указываем - БД сама сгенерирует
                ID_faculty = createDto.ID_faculty,
                ID_course = createDto.ID_course,
                ID_group = createDto.GroupId,
                Name = createDto.Name?.Trim(),
                
                CreatedBy = "admin",
                CreatedAt = DateTime.UtcNow
            };

            // Способ 1: Обычное сохранение
            _context.subjects.Add(subject);
            await _context.SaveChangesAsync();

            // Способ 2: RAW SQL (если Entity Framework не работает)
            /*
            var sql = @"INSERT INTO subjects (ID_faculty, ID_course, ID_group, Name, Code, Description, CreatedBy, CreatedAt) 
                       VALUES (@facultyId, @courseId, @groupId, @name, @code, @desc, @createdBy, @createdAt);
                       SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@facultyId", createDto.ID_faculty),
                new SqlParameter("@courseId", createDto.ID_course),
                new SqlParameter("@groupId", createDto.GroupId),
                new SqlParameter("@name", createDto.Name),
                new SqlParameter("@code", (object)createDto.Code ?? DBNull.Value),
                new SqlParameter("@desc", (object)createDto.Description ?? DBNull.Value),
                new SqlParameter("@createdBy", "admin"),
                new SqlParameter("@createdAt", DateTime.UtcNow)
            };

            var newId = await _context.Database.ExecuteSqlRawAsync(sql, parameters);
            subject.ID_subject = Convert.ToInt32(newId);
            */

            return Ok(new SubjectResponseDto
            {
                ID_subject = subject.ID_subject,
                Name = subject.Name,
                FacultyName = "Загрузится позже",
                CourseNumber = "Загрузится позже",
                GroupId = subject.ID_group,
                TeachersCount = 0
            });
        }
        catch (Exception ex)
        {
            // Детальная диагностика
            var errorDetails = new StringBuilder();
            errorDetails.AppendLine($"Message: {ex.Message}");

            if (ex.InnerException != null)
            {
                errorDetails.AppendLine($"Inner: {ex.InnerException.Message}");
                errorDetails.AppendLine($"Type: {ex.InnerException.GetType().Name}");
            }

            // Проверяем, не в Entity ли проблема с ID
            var innerEx = ex.InnerException;
            while (innerEx != null)
            {
                if (innerEx.Message.Contains("IDENTITY_INSERT"))
                {
                    // Это значит, что в Subject где-то установлен ID_subject
                    errorDetails.AppendLine("ПРОБЛЕМА: Entity пытается вставить значение в ID_subject");
                    errorDetails.AppendLine("Решение: Проверьте модель Subject - свойство ID_subject должно быть [DatabaseGenerated(DatabaseGeneratedOption.Identity)]");
                }
                innerEx = innerEx.InnerException;
            }

            return BadRequest($"Ошибка: {errorDetails.ToString()}");
        }
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<SubjectResponseDto>> Update(int id, SubjectCreateDto updateDto)
    {
        var subject = await _repository.GetByIdAsync(id);
        if (subject == null) return NotFound();

        subject.ID_faculty = updateDto.ID_faculty;
        subject.ID_course = updateDto.ID_course;
        subject.Name = updateDto.Name;

        var updated = await _repository.UpdateAsync(subject);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Subject soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Subject restored successfully" });
    }

    [HttpGet("deleted")]
    [AllowAnonymous]
    public async Task<ActionResult> GetDeleted()
    {
        var deleted = await _repository.GetDeletedAsync();
        return Ok(deleted.Select(MapToDto));
    }

    [HttpDelete("hard/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> HardDelete(int id)
    {
        var result = await _repository.HardDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Subject permanently deleted successfully" });
    }

    [HttpGet("by-faculty/{facultyId}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetByFaculty(int facultyId)
    {
        var subjects = await _context.subjects
            .Where(s => s.DeletedAt == null && s.ID_faculty == facultyId)
            .Include(s => s.Course)
            .Include(s => s.TeacherSubjects.Where(ts => ts.DeletedAt == null))
            .ThenInclude(ts => ts.Teacher)
            .Select(s => new
            {
                s.ID_subject,
                s.Name,
                Course = s.Course.Number,
                Teachers = s.TeacherSubjects.Select(ts => new
                {
                    ts.Teacher.ID_teacher,
                    FullName = $"{ts.Teacher.LastName} {ts.Teacher.FirstName}"
                }),
                s.CreatedBy,
                s.CreatedAt
            })
            .ToListAsync();

        return Ok(subjects);
    }
    [HttpGet("group-by-subject/{subjectId}")]
    [AllowAnonymous]
    public async Task<ActionResult<Group>> GetGroupBySubject(int subjectId)
    {
        try
        {
           
            var subject = await _context.subjects
                .FirstOrDefaultAsync(s => s.ID_subject == subjectId);

            if (subject == null)
                return NotFound($"Subject with ID {subjectId} not found");

            
            if (subject.ID_group == 0) 
                return NotFound($"Subject {subjectId} has no associated group (ID_group = 0)");

            var group = await _context.groups
                .FirstOrDefaultAsync(g => g.ID_group == subject.ID_group);

            if (group == null)
                return NotFound($"Group with ID {subject.ID_group} not found");

            return Ok(group);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    [HttpGet("by-course/{courseId}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetByCourse(int courseId)
    {
        var subjects = await _context.subjects
            .Where(s => s.DeletedAt == null && s.ID_course == courseId)
            .Include(s => s.Faculty)
            .Select(s => new
            {
                s.ID_subject,
                s.Name,
                Faculty = s.Faculty.Name,
                s.CreatedBy,
                s.CreatedAt
            })
            .ToListAsync();

        return Ok(subjects);
    }

    [HttpGet("audit/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var subject = await _repository.GetByIdAsync(id);
        if (subject == null) return NotFound();

        return Ok(new
        {
            subject.ID_subject,
            subject.CreatedBy,
            subject.CreatedAt,
            subject.UpdatedBy,
            subject.UpdatedAt,
            subject.DeletedAt
        });
    }

    private SubjectResponseDto MapToDto(Subject subject)
    {
        return new SubjectResponseDto
        {
            ID_subject = subject.ID_subject,
            GroupId = subject.ID_group,
            Name = subject.Name,
            FacultyName = subject.Faculty?.Name ?? "Unknown",
            CourseNumber = subject.Course?.Number ?? "Unknown",
            TeachersCount = subject.TeacherSubjects?.Count(ts => ts.DeletedAt == null) ?? 0
        };
    }
}