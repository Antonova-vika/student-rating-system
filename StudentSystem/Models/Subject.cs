using System.ComponentModel.DataAnnotations.Schema;

namespace StudentSystem.Models;
public class Subject : BaseModel
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ID_subject { get; set; }
    
    public int ID_faculty { get; set; }
    public int ID_course { get; set; }
    public int ID_group { get; set; }
    public string Name { get; set; } = string.Empty;
    public Faculty Faculty { get; set; } = null!;
    public Course Course { get; set; } = null!;
    public ICollection<TeacherSubject> TeacherSubjects { get; set; } = new List<TeacherSubject>();
    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
