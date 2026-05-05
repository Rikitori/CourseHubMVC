using Microsoft.AspNetCore.Identity;

namespace CourseHubMVC.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string Role { get; set; } = "Student"; // Admin, Instructor, Student
        public string? ProfilePictureUrl { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Navigation properties
        public ICollection<Course>? CoursesCreated { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
