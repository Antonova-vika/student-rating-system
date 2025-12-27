using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;
using StudentSystem.Services;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeachersController : ControllerBase
{
    private readonly IBaseRepository<Teacher> _repository;
    private readonly AppDbContext _context;
    private readonly INameGeneratorService _nameGenerator;

    public TeachersController(IBaseRepository<Teacher> repository, AppDbContext context, INameGeneratorService nameGenerator)
    {
        _repository = repository;
        _context = context;
        _nameGenerator = nameGenerator;
    }

    [HttpGet]
    //[Authorize(Roles = "Admin,Teacher,Student")]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TeacherResponseDto>>> GetAll()
    {
        var teachers = await _context.teachers
            .Where(t => t.DeletedAt == null)
            .Include(t => t.TeacherSubjects)
            .ThenInclude(ts => ts.Subject)
            .ToListAsync();

        return Ok(teachers.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TeacherResponseDto>> GetById(int id)
    {
        var teacher = await _context.teachers
            .Where(t => t.DeletedAt == null)
            .Include(t => t.TeacherSubjects)
            .ThenInclude(ts => ts.Subject)
            .FirstOrDefaultAsync(t => t.ID_teacher == id);

        if (teacher == null) return NotFound();
        return Ok(MapToDto(teacher));
    }

    [HttpPost]
    [AllowAnonymous]
    
    public async Task<ActionResult<TeacherResponseDto>> Create(TeacherCreateDto createDto)
    {
        var teacher = new Teacher
        {
            LastName = createDto.LastName,
            FirstName = createDto.FirstName,
            MiddleName = createDto.MiddleName,
            Email = createDto.Email
        };

        var created = await _repository.CreateAsync(teacher);
        return CreatedAtAction(nameof(GetById), new { id = created.ID_teacher }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<TeacherResponseDto>> Update(int id, TeacherCreateDto updateDto)
    {
        var teacher = await _repository.GetByIdAsync(id);
        if (teacher == null) return NotFound();

        teacher.LastName = updateDto.LastName;
        teacher.FirstName = updateDto.FirstName;
        teacher.MiddleName = updateDto.MiddleName;

        var updated = await _repository.UpdateAsync(teacher);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Teacher soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Teacher restored successfully" });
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
        return Ok(new { message = "Teacher permanently deleted successfully" });
    }

    [HttpPost("generate/{count}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GenerateTeachers(int count)
    {
        try
        {
            var teachers = new List<Teacher>();
            var usedNames = new HashSet<string>();

            for (int i = 0; i < count; i++)
            {
                var (firstName, lastName, middleName) = _nameGenerator.GenerateSlavicTeacherName();
                var fullName = $"{lastName} {firstName} {middleName}";

                while (usedNames.Contains(fullName))
                {
                    (firstName, lastName, middleName) = _nameGenerator.GenerateSlavicTeacherName();
                    fullName = $"{lastName} {firstName} {middleName}";
                }
                usedNames.Add(fullName);

                teachers.Add(new Teacher
                {
                    FirstName = firstName,
                    LastName = lastName,
                    MiddleName = middleName
                });
            }

            await _repository.CreateRangeAsync(teachers);

            var maleCount = teachers.Count(t => !t.LastName.EndsWith("а"));
            var femaleCount = teachers.Count(t => t.LastName.EndsWith("а"));

            return Ok(new
            {
                Message = $"Generated {count} unique teachers",
                Statistics = new
                {
                    Total = count,
                    Male = maleCount,
                    Female = femaleCount
                }
            });
        }
        catch (Exception ex)
        {
            return BadRequest($"Error generating teachers: {ex.Message}");
        }
    }

    [HttpGet("with-subjects")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult> GetTeachersWithSubjects()
    {
        var teachers = await _context.teachers
            .Where(t => t.DeletedAt == null)
            .Include(t => t.TeacherSubjects)
            .ThenInclude(ts => ts.Subject)
            .Select(t => new
            {
                t.ID_teacher,
                FullName = $"{t.LastName} {t.FirstName} {t.MiddleName}",
                Subjects = t.TeacherSubjects.Select(ts => new
                {
                    ts.Subject.ID_subject,
                    ts.Subject.Name
                }),
                SubjectsCount = t.TeacherSubjects.Count,
                t.CreatedBy,
                t.CreatedAt,
                t.UpdatedBy,
                t.UpdatedAt
            })
            .OrderByDescending(t => t.SubjectsCount)
            .ToListAsync();

        return Ok(teachers);
    }

    [HttpGet("without-subjects")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> GetTeachersWithoutSubjects()
    {
        var teachers = await _context.teachers
            .Where(t => t.DeletedAt == null && !t.TeacherSubjects.Any())
            .Select(t => new
            {
                t.ID_teacher,
                FullName = $"{t.LastName} {t.FirstName} {t.MiddleName}",
                t.CreatedBy,
                t.CreatedAt
            })
            .ToListAsync();

        return Ok(new
        {
            Count = teachers.Count,
            Teachers = teachers
        });
    }

    [HttpPost("{teacherId}/assign-to-subject/{subjectId}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> AssignToSubject(int teacherId, int subjectId)
    {
        try
        {
            var teacher = await _context.teachers.FindAsync(teacherId);
            if (teacher == null || teacher.DeletedAt != null)
                return NotFound($"Teacher with ID {teacherId} not found");

            var subject = await _context.subjects.FindAsync(subjectId);
            if (subject == null || subject.DeletedAt != null)
                return NotFound($"Subject with ID {subjectId} not found");

            var existingAssignment = await _context.teachers_subjects
                .FirstOrDefaultAsync(ts => ts.ID_teacher == teacherId && ts.ID_subject == subjectId && ts.DeletedAt == null);

            if (existingAssignment != null)
                return BadRequest("This teacher is already assigned to this subject");

            var teacherSubject = new TeacherSubject
            {
                ID_teacher = teacherId,
                ID_subject = subjectId
            };

            _context.teachers_subjects.Add(teacherSubject);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = $"Teacher {teacher.LastName} {teacher.FirstName} assigned to subject {subject.Name}",
                AssignmentId = teacherSubject.ID_total
            });
        }
        catch (Exception ex)
        {
            return BadRequest($"Error assigning teacher to subject: {ex.Message}");
        }
    }

    [HttpDelete("{teacherId}/remove-from-subject/{subjectId}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> RemoveFromSubject(int teacherId, int subjectId)
    {
        try
        {
            var assignment = await _context.teachers_subjects
                .FirstOrDefaultAsync(ts => ts.ID_teacher == teacherId && ts.ID_subject == subjectId && ts.DeletedAt == null);

            if (assignment == null)
                return NotFound("Assignment not found");

            var result = await _repository.SoftDeleteAsync(assignment.ID_total);
            if (!result) return BadRequest("Error removing assignment");

            return Ok("Teacher removed from subject successfully");
        }
        catch (Exception ex)
        {
            return BadRequest($"Error removing teacher from subject: {ex.Message}");
        }
    }

    [HttpGet("search")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult> SearchTeachers([FromQuery] string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return BadRequest("Search term is required");

        var teachers = await _context.teachers
            .Where(t => t.DeletedAt == null &&
                       (t.LastName.Contains(searchTerm) ||
                        t.FirstName.Contains(searchTerm) ||
                        t.MiddleName.Contains(searchTerm)))
            .Select(t => new
            {
                t.ID_teacher,
                FullName = $"{t.LastName} {t.FirstName} {t.MiddleName}",
                SubjectsCount = t.TeacherSubjects.Count(ts => ts.DeletedAt == null),
                t.CreatedBy,
                t.CreatedAt
            })
            .ToListAsync();

        return Ok(new
        {
            SearchTerm = searchTerm,
            Results = teachers
        });
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var teacher = await _repository.GetByIdAsync(id);
        if (teacher == null) return NotFound();

        return Ok(new
        {
            teacher.ID_teacher,
            teacher.CreatedBy,
            teacher.CreatedAt,
            teacher.UpdatedBy,
            teacher.UpdatedAt,
            teacher.DeletedAt
        });
    }

    private TeacherResponseDto MapToDto(Teacher teacher)
    {
        return new TeacherResponseDto
        {
            ID_teacher = teacher.ID_teacher,
            FullName = $"{teacher.LastName} {teacher.FirstName} {teacher.MiddleName}",
            SubjectsCount = teacher.TeacherSubjects?.Count(ts => ts.DeletedAt == null) ?? 0
        };
    }
}