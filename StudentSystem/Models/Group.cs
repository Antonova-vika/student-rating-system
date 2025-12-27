namespace StudentSystem.Models;
public class Group : BaseModel
{
    public int ID_group { get; set; }
    public int ID_faculty { get; set; }
    public int ID_course { get; set; }
   
    public string Name { get; set; } = string.Empty;
    public Faculty Faculty { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public ICollection<Student> Students { get; set; } = new List<Student>();
}
