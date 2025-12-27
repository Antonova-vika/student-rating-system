namespace StudentSystem.DTOs;

public class FacultyCreateDto
{
    public string Name { get; set; } = string.Empty;
}

public class FacultyResponseDto
{
    public int ID_faculty { get; set; }
    public string Name { get; set; } = string.Empty;
    public int GroupsCount { get; set; }
    public int SubjectsCount { get; set; }
}