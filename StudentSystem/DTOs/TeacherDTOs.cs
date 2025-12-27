namespace StudentSystem.DTOs;

public class TeacherCreateDto
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

public class TeacherResponseDto
{
    public int ID_teacher { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int SubjectsCount { get; set; }
}