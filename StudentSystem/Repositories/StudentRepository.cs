using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.Models;

namespace StudentSystem.Repositories;

public class StudentRepository : BaseRepository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext context, IHttpContextAccessor httpContextAccessor)
       : base(context, httpContextAccessor)
    {
    }

    public async Task<IEnumerable<Student>> GetByGroupAsync(int groupId)
    {
        return await _dbSet
            .Include(s => s.Group)
            .ThenInclude(g => g.Faculty)
            .Where(s => s.ID_group == groupId)
            .ToListAsync();
    }

    public async Task<Student?> GetWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(s => s.Group)
            .ThenInclude(g => g.Faculty)
            
            .FirstOrDefaultAsync(s => s.ID_student == id && s.DeletedAt == null);
    }

    public async Task<Student?> GetWithGroupDetailsAsync(int id)
    {
        return await _context.students
            .Include(s => s.Group)
                .ThenInclude(g => g.Faculty)
            .Include(s => s.Group)
                .ThenInclude(g => g.Course)
            .FirstOrDefaultAsync(s => s.ID_student == id);
    }

    public override async Task<Student?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(s => s.Group)
            .FirstOrDefaultAsync(s => s.ID_student == id);
    }
}