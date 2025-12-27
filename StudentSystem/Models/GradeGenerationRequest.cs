namespace StudentSystem.Models
{
    public class GradeGenerationRequest
    {
        public int? StudentCount { get; set; }
        public int? MinGradesPerStudent { get; set; }
        public int? MaxGradesPerStudent { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
