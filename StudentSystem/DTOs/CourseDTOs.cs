namespace StudentSystem.DTOs;

public class CourseCreateDto
{
    public string Number { get; set; } = string.Empty;
}

public class CourseResponseDto
{
    public int ID_course { get; set; }
    public string Number { get; set; } = string.Empty;
    public int GroupsCount { get; set; }
    public int SubjectsCount { get; set; }
}