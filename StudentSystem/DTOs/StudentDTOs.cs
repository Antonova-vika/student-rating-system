namespace StudentSystem.DTOs;

public class StudentCreateDto
{
    public int ID_group { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class StudentUpdateDto
{
    public int ID_group { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class StudentResponseDto
{
    public int ID_student { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;
    
}

public class StudentDashboardDto
{
    public StudentResponseDto Profile { get; set; } = new();
    public decimal AverageGrade { get; set; }
    public int Rank { get; set; }
    public int TotalInGroup { get; set; }
    public int SubjectsCount { get; set; }
    public decimal Performance { get; set; }
    public List<StudentGradeDto> Grades { get; set; } = new();
    public List<SubjectProgressDto> SubjectsProgress { get; set; } = new();
}

public class StudentGradeDto
{
    public int ID_grade { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public string TeacherName { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public DateTime DateAssigned { get; set; }
    public string GradeType { get; set; } = "Оценка";
}

public class SubjectProgressDto
{
    public string SubjectName { get; set; } = string.Empty;
    public decimal AverageGrade { get; set; }
    public int GradesCount { get; set; }
    public decimal Progress { get; set; }
}

public class ChartDataDto
{
    public List<string> Labels { get; set; } = new();
    public List<decimal> Data { get; set; } = new();
}