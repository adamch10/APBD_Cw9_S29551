namespace UniversityTasksDbFirstApi.DTOs
{
    public class StudentDashboardDto
    {
        public int IdStudent { get; set; }
        public string IndexNumber { get; set; } = null!;
        public string FullName { get; set; } = null!; // Użyjemy tu naszej właściwości z klasy partial
        public string Status { get; set; } = null!;
        public List<string> EnrolledCourses { get; set; } = new();
        public List<SubmissionDto> Submissions { get; set; } = new();
    }
}
