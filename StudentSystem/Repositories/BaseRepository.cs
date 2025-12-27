using Microsoft.EntityFrameworkCore;
using StudentSystem.Data;
using StudentSystem.Models;
using System.Data.SqlTypes;
using System.Security.Claims;

namespace StudentSystem.Repositories;

public class BaseRepository<T> : IBaseRepository<T> where T : BaseModel
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;
    protected readonly IHttpContextAccessor _httpContextAccessor;

    public BaseRepository(AppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _dbSet = context.Set<T>();
        _httpContextAccessor = httpContextAccessor;
    }

    private string GetCurrentUsername()
    {
        return _httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "System";
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        try
        {
            return await _dbSet
                .Where(e => e.DeletedAt == null)
                .AsNoTracking()
                .ToListAsync();
        }
        catch (SqlNullValueException)
        {
            
            Console.WriteLine("Обнаружены NULL значения в базе данных");

            
            return await _dbSet
                .AsNoTracking()
                .ToListAsync();
        }
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FirstOrDefaultAsync(e => EF.Property<int>(e, GetIdPropertyName()) == id && e.DeletedAt == null);
    }

    public virtual async Task<T> CreateAsync(T entity)
    {
        var username = GetCurrentUsername();
        var now = DateTime.UtcNow;

        entity.CreatedBy = username;
        entity.CreatedAt = now;
        entity.UpdatedBy = username;
        entity.UpdatedAt = now;

        _dbSet.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task CreateRangeAsync(IEnumerable<T> entities)
    {
        var username = GetCurrentUsername();
        var now = DateTime.UtcNow;

        foreach (var entity in entities)
        {
            entity.CreatedBy = username;
            entity.CreatedAt = now;
            entity.UpdatedBy = username;
            entity.UpdatedAt = now;
        }

        _dbSet.AddRange(entities);
        await _context.SaveChangesAsync();
    }

    public virtual async Task<T> UpdateAsync(T entity)
    {
        entity.UpdatedBy = GetCurrentUsername();
        entity.UpdatedAt = DateTime.UtcNow;

        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task<bool> SoftDeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;

        entity.DeletedAt = DateTime.UtcNow;
        entity.UpdatedBy = GetCurrentUsername();
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public virtual async Task<bool> RestoreAsync(int id)
    {
        var entity = await _dbSet.FirstOrDefaultAsync(e => EF.Property<int>(e, GetIdPropertyName()) == id && e.DeletedAt != null);
        if (entity == null) return false;

        entity.DeletedAt = null;
        entity.UpdatedBy = GetCurrentUsername();
        entity.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public virtual async Task<IEnumerable<T>> GetDeletedAsync()
    {
        return await _dbSet.Where(e => e.DeletedAt != null).ToListAsync();
    }

    public virtual async Task<bool> HardDeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity == null) return false;

        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

   
    private string GetIdPropertyName()
    {
        var type = typeof(T);
        if (type == typeof(Student)) return "ID_student";
        if (type == typeof(Teacher)) return "ID_teacher";
        if (type == typeof(Faculty)) return "ID_faculty";
        if (type == typeof(Course)) return "ID_course";
        if (type == typeof(Group)) return "ID_group";
        if (type == typeof(Subject)) return "ID_subject";
        if (type == typeof(TeacherSubject)) return "ID_total";
        if (type == typeof(Grade)) return "ID_grade";
        if (type == typeof(User)) return "Id";

        return "Id";
    }
}