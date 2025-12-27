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
public class FacultiesController : ControllerBase
{
    private readonly IBaseRepository<Faculty> _repository;
    private readonly AppDbContext _context;

    public FacultiesController(IBaseRepository<Faculty> repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IEnumerable<FacultyResponseDto>>> GetAll()
    {
        var faculties = await _repository.GetAllAsync();
        return Ok(faculties.Select(MapToDto));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<FacultyResponseDto>> GetById(int id)
    {
        var faculty = await _context.faculty
            .Include(f => f.Groups)
            .Include(f => f.Subjects)
            .FirstOrDefaultAsync(f => f.ID_faculty == id && f.DeletedAt == null);

        if (faculty == null) return NotFound();
        return Ok(MapToDto(faculty));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<FacultyResponseDto>> Create(FacultyCreateDto createDto)
    {
        var faculty = new Faculty
        {
            Name = createDto.Name
        };

        var created = await _repository.CreateAsync(faculty);
        return CreatedAtAction(nameof(GetById), new { id = created.ID_faculty }, MapToDto(created));
    }

    [HttpPut("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<FacultyResponseDto>> Update(int id, FacultyCreateDto updateDto)
    {
        var faculty = await _repository.GetByIdAsync(id);
        if (faculty == null) return NotFound();

        faculty.Name = updateDto.Name;

        var updated = await _repository.UpdateAsync(faculty);
        return Ok(MapToDto(updated));
    }

    [HttpDelete("soft/{id}")]
    [AllowAnonymous]
    public async Task<ActionResult> SoftDelete(int id)
    {
        var result = await _repository.SoftDeleteAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Faculty soft deleted successfully" });
    }

    [HttpPost("restore/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> Restore(int id)
    {
        var result = await _repository.RestoreAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Faculty restored successfully" });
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
        return Ok(new { message = "Faculty permanently deleted successfully" });
    }

    [HttpGet("audit/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> GetAuditInfo(int id)
    {
        var faculty = await _repository.GetByIdAsync(id);
        if (faculty == null) return NotFound();

        return Ok(new
        {
            faculty.ID_faculty,
            faculty.CreatedBy,
            faculty.CreatedAt,
            faculty.UpdatedBy,
            faculty.UpdatedAt,
            faculty.DeletedAt
        });
    }

    private FacultyResponseDto MapToDto(Faculty faculty)
    {
        return new FacultyResponseDto
        {
            ID_faculty = faculty.ID_faculty,
            Name = faculty.Name,
            GroupsCount = faculty.Groups?.Count(g => g.DeletedAt == null) ?? 0,
            SubjectsCount = faculty.Subjects?.Count(s => s.DeletedAt == null) ?? 0
        };
    }
}