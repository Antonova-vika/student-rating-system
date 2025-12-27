namespace StudentSystem.Models;
public class Teacher : BaseModel
{
    public int ID_teacher { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public ICollection<TeacherSubject> TeacherSubjects { get; set; } = new List<TeacherSubject>();
}