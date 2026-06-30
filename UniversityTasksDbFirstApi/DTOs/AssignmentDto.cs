namespace UniversityTasksDbFirstApi.DTOs
{
    public class AssignmentDto
    {
        public int IdAssignment { get; set; }
        public string Title { get; set; } = null!;
        public DateTime DueDate { get; set; }
        public int MaxPoints { get; set; }
        public bool IsPublished { get; set; }
        public int SubmissionsCount { get; set; }
    }
}
