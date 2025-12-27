using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.DTOs;
using StudentSystem.Models;
using StudentSystem.Repositories;

namespace StudentSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeacherSubjectsController : ControllerBase
{
    private readonly IBaseRepository<TeacherSubject> _repository;
    private readonly AppDbContext _context;

    public TeacherSubjectsController(IBaseRepository<TeacherSubject> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<TeacherSubjectResponseDto>>> GetAll()
    {
        var teacherSubjects = await _context.teachers_subjects
            .Where(ts => ts.DeletedAt == null)
            .Include(ts => ts.Teacher)
            .Include(ts => ts.Subject)
            .ToListAsync();

        return Ok(teacherSubjects.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult<TeacherSubjectResponseDto>> GetById(int id)
    {
        var teacherSubject = await _context.teachers_subjects
            .Where(ts => ts.DeletedAt == null)
            .Include(ts => ts.Teacher)
            .Include(ts => ts.Subject)
            .FirstOrDefaultAsync(ts => ts.ID_total == id);

        if (teacherSubject == null) return NotFound();
        return Ok(MapToDto(teacherSubject));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<TeacherSubjectResponseDto>> Create(TeacherSubjectCreateDto createDto)
    {
        var teacherSubject = new TeacherSubject
        {
            ID_teacher = createDto.ID_teacher,
            ID_subject = createDto.ID_subject
        };

        var created = await _repository.CreateAsync(teacherSubject);
        return CreatedAtAction(nameof(GetById), new { id = created.ID_total }, MapToDto(created));
    }

    [HttpDelete("soft/{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Teacher-subject assignment soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Teacher-subject assignment restored successfully" });
    }

    [HttpGet("deleted")]
    [Authorize(Roles = "Admin,Teacher")]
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
        return Ok(new { message = "Teacher-subject assignment permanently deleted successfully" });
    }

    [HttpPost("assign")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> AssignTeacherToSubject(TeacherSubjectCreateDto createDto)
    {
        try
        {
            var teacher = await _context.teachers.FindAsync(createDto.ID_teacher);
            if (teacher == null || teacher.DeletedAt != null)
                return NotFound($"Teacher with ID {createDto.ID_teacher} not found");

            var subject = await _context.subjects.FindAsync(createDto.ID_subject);
            if (subject == null || subject.DeletedAt != null)
                return NotFound($"Subject with ID {createDto.ID_subject} not found");

            var existing = await _context.teachers_subjects
                .FirstOrDefaultAsync(ts => ts.ID_teacher == createDto.ID_teacher &&
                                         ts.ID_subject == createDto.ID_subject &&
                                         ts.DeletedAt == null);

           if (existing != null)
                return BadRequest("This teacher is already assigned to this subject");

            var teacherSubject = new TeacherSubject
            {
                ID_teacher = createDto.ID_teacher,
                ID_subject = createDto.ID_subject
            };

            var created = await _repository.CreateAsync(teacherSubject);
           return CreatedAtAction(nameof(GetById), new { id = created.ID_total }, MapToDto(created));
        }
        catch (Exception ex)
        {
            return BadRequest($"Error assigning teacher to subject: {ex.Message}");
        }
    }

    [HttpGet("by-teacher/{teacherId}")]
    [AllowAnonymous]
    public async Task<ActionResult> GetByTeacher(int teacherId)
    {
        var assignments = await _context.teachers_subjects
            .Where(ts => ts.DeletedAt == null && ts.ID_teacher == teacherId)
            .Include(ts => ts.Subject)
            .ThenInclude(s => s.Faculty)
            .Select(ts => new
            {
                ts.ID_total,
                SubjectId = ts.Subject.ID_subject,
                SubjectName = ts.Subject.Name,
                Faculty = ts.Subject.Faculty.Name,
                ts.CreatedBy,
                ts.CreatedAt
            })
            .ToListAsync();

        return Ok(assignments);
    }
    
    [HttpGet("by-subject/{subjectId}")]
    [Authorize(Roles = "Admin,Teacher,Student")]
    public async Task<ActionResult> GetBySubject(int subjectId)
    {
        var assignments = await _context.teachers_subjects
            .Where(ts => ts.DeletedAt == null && ts.ID_subject == subjectId)
            .Include(ts => ts.Teacher)
            .Select(ts => new
            {
                ts.ID_total,
                TeacherId = ts.Teacher.ID_teacher,
                TeacherName = $"{ts.Teacher.LastName} {ts.Teacher.FirstName}",
                ts.CreatedBy,
                ts.CreatedAt
            })
            .ToListAsync();

        return Ok(assignments);
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var teacherSubject = await _repository.GetByIdAsync(id);
        if (teacherSubject == null) return NotFound();

        return Ok(new
        {
            teacherSubject.ID_total,
            teacherSubject.CreatedBy,
            teacherSubject.CreatedAt,
            teacherSubject.UpdatedBy,
            teacherSubject.UpdatedAt,
            teacherSubject.DeletedAt
        });
    }

    private TeacherSubjectResponseDto MapToDto(TeacherSubject teacherSubject)
    {
        return new TeacherSubjectResponseDto
        {
            ID_total = teacherSubject.ID_total,
            TeacherName = $"{teacherSubject.Teacher?.LastName} {teacherSubject.Teacher?.FirstName}",
            SubjectName = teacherSubject.Subject?.Name ?? "Unknown"
        };
    }
}