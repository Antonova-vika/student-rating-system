namespace StudentSystem.Models;
public class Student : BaseModel
{
    public int ID_student { get; set; }
    public int ID_group { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Group Group { get; set; } = null!;
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();

    public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
}
