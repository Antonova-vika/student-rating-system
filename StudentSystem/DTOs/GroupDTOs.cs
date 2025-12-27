namespace StudentSystem.DTOs;

public class GroupCreateDto
{
    public int ID_faculty { get; set; }
    public int ID_course { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class GroupResponseDto
{
    public int ID_group { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FacultyName { get; set; } = string.Empty;
    public string CourseNumber { get; set; } = string.Empty;
    public int StudentsCount { get; set; }
}

