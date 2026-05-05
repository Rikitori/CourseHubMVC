namespace CourseHubMVC.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public DateTime? CompletedDate { get; set; }
        public bool IsCompleted { get; set; } = false;

        // Navigation properties
        public ApplicationUser? Student { get; set; }
        public Course? Course { get; set; }
    }
}
