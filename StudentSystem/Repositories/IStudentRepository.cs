using StudentSystem.Models;

namespace StudentSystem.Repositories;

public interface IStudentRepository : IBaseRepository<Student>
{
    Task<IEnumerable<Student>> GetByGroupAsync(int groupId);

    Task<Student?> GetWithDetailsAsync(int id);
}