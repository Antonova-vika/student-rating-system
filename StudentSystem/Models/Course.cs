namespace StudentSystem.Models;
public class Course : BaseModel
{
    public int ID_course { get; set; }
    public string Number { get; set; } = string.Empty;
    public int ID_faculty { get; set; }
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}
