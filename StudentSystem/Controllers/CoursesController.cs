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
public class CoursesController : ControllerBase
{
    private readonly IBaseRepository<Course> _repository;
    private readonly AppDbContext _context;

    public CoursesController(IBaseRepository<Course> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<CourseResponseDto>>> GetAll()
    {
        var courses = await _repository.GetAllAsync();
        return Ok(courses.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<CourseResponseDto>> GetById(int id)
    {
        var course = await _context.courses
            .Include(c => c.Groups)
            .Include(c => c.Subjects)
            .FirstOrDefaultAsync(c => c.ID_course == id && c.DeletedAt == null);

        if (course == null) return NotFound();
        return Ok(MapToDto(course));
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<CourseResponseDto>> Create(CourseCreateDto createDto)
    {
        var course = new Course
        {
            Number = createDto.Number
        };

        var created = await _repository.CreateAsync(course);
        return CreatedAtAction(nameof(GetById), new { id = created.ID_course }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<CourseResponseDto>> Update(int id, CourseCreateDto updateDto)
    {
        var course = await _repository.GetByIdAsync(id);
        if (course == null) return NotFound();

        course.Number = updateDto.Number;

        var updated = await _repository.UpdateAsync(course);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Course soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Course restored successfully" });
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
        return Ok(new { message = "Course permanently deleted successfully" });
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var course = await _repository.GetByIdAsync(id);
        if (course == null) return NotFound();

        return Ok(new
        {
            course.ID_course,
            course.CreatedBy,
            course.CreatedAt,
            course.UpdatedBy,
            course.UpdatedAt,
            course.DeletedAt
        });
    }

    private CourseResponseDto MapToDto(Course course)
    {
        return new CourseResponseDto
        {
            ID_course = course.ID_course,
            Number = course.Number,
            GroupsCount = course.Groups?.Count(g => g.DeletedAt == null) ?? 0,
            SubjectsCount = course.Subjects?.Count(s => s.DeletedAt == null) ?? 0
        };
    }
}