namespace StudentSystem.DTOs
{
    public class StudentRatingDto
    {
        public int Position { get; set; }
        public int StudentId { get; set; }
        public string Initials { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public decimal AverageGrade { get; set; }
        public int TotalGrades { get; set; }
        public string GroupName { get; set; } = string.Empty;

        public class GroupRatingResponseDto
        {
            public string GroupName { get; set; } = string.Empty;
            public string FacultyName { get; set; } = string.Empty;
            public int TotalStudents { get; set; }
            public DateTime GeneratedAt { get; set; }
            public List<StudentRatingDto> Ratings { get; set; } = new();
        }
    }
}