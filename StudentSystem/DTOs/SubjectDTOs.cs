namespace StudentSystem.DTOs;

public class SubjectCreateDto
{
    public int ID_faculty { get; set; }
    public int ID_course { get; set; }
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class SubjectResponseDto
{
    public int ID_subject { get; set; }
    public int GroupId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;
    public int TeachersCount { get; set; }
}