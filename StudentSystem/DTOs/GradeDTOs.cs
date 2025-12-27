using System.ComponentModel.DataAnnotations;

namespace StudentSystem.DTOs;



public class GradeCreateDto
{
    [Required(ErrorMessage = "ID_student is required")]
    [Range(1, int.MaxValue, ErrorMessage = "ID_student must be positive")]
    public int ID_student { get; set; }

    [Required(ErrorMessage = "ID_subject is required")]
    [Range(1, int.MaxValue, ErrorMessage = "ID_subject must be positive")]
    public int ID_subject { get; set; }

    [Required(ErrorMessage = "ID_teacher is required")]
    [Range(1, int.MaxValue, ErrorMessage = "ID_teacher must be positive")]
    public int ID_teacher { get; set; }

    [Required(ErrorMessage = "Score is required")]
    [Range(2, 5, ErrorMessage = "Score must be between 2 and 5")]
    public decimal Score { get; set; }

    public DateTime DateAssigned { get; set; } = DateTime.UtcNow;
}

public class GradeResponseDto
{
    public int ID_grade { get; set; }
    public int ID_student { get; set; } 
    public int ID_subject { get; set; } 
    public int ID_teacher { get; set; } 
    public string StudentName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty; 
    public decimal Score { get; set; }
    public DateTime DateAssigned { get; set; }
}

public class GradeGenerationRequestDto
{
    public int? StudentCount { get; set; }
    public int? MinGradesPerStudent { get; set; } = 3;
    public int? MaxGradesPerStudent { get; set; } = 8;
    public DateTime? StartDate { get; set; } = new DateTime(2024, 1, 1);
    public DateTime? EndDate { get; set; } = DateTime.Now;
    public List<int>? SubjectIds { get; set; }
    public List<int>? TeacherIds { get; set; }
}