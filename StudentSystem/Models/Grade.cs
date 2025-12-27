namespace StudentSystem.Models;
public class Grade : BaseModel
{
    public int ID_grade { get; set; }
    public int ID_student { get; set; }
    public int ID_subject { get; set; }

    public int ID_teacher { get; set; }
    public decimal Score { get; set; }
    public DateTime DateAssigned { get; set; } = DateTime.UtcNow;
    public Student Student { get; set; } = null!;
    public Subject Subject { get; set; } = null!;

    public virtual Teacher Teacher { get; set; }

}