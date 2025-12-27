namespace StudentSystem.Models;
public class TeacherSubject : BaseModel
{
    public int ID_total { get; set; }
    public int ID_teacher { get; set; }
    public int ID_subject { get; set; }
    public Teacher Teacher { get; set; } = null!;
    public Subject Subject { get; set; } = null!;
}