using System.ComponentModel.DataAnnotations;

namespace CourseHubMVC.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Tên khóa học là bắt buộc")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Tên khóa học phải từ 10 đến 200 ký tự")]
        public string CourseName { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        public string InstructorId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        public int CategoryId { get; set; }

        public string? ImageUrl { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        // Navigation properties
        public ApplicationUser? Instructor { get; set; }
        public Category? Category { get; set; }
        public ICollection<Lesson>? Lessons { get; set; }
        public ICollection<Enrollment>? Enrollments { get; set; }
    }
}
