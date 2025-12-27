namespace StudentSystem.DTOs;

public class TeacherSubjectCreateDto
{
    public int ID_teacher { get; set; }
    public int ID_subject { get; set; }
}

public class TeacherSubjectResponseDto
{
    public int ID_total { get; set; }
    public string TeacherName { get; set; } = string.Empty;

    public string SubjectName { get; set; } = string.Empty;
}