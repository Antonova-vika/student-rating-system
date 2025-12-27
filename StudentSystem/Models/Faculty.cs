namespace StudentSystem.Models;
public class Faculty : BaseModel
{
    public int ID_faculty { get; set; }
    public string Name { get; set; } = string.Empty;
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
}