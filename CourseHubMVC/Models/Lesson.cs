using System.ComponentModel.DataAnnotations;

namespace CourseHubMVC.Models
{
    public class Lesson
    {
        public int LessonId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required(ErrorMessage = "Tiêu đề bài giảng là bắt buộc")]
        [StringLength(200)]
        public string LessonTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nội dung là bắt buộc")]
        public string? Content { get; set; }

        [RegularExpression(@"(https?://)?(www\.)?(youtube|youtu)\.(com|be)/.*", 
            ErrorMessage = "Vui lòng nhập link YouTube hợp lệ hoặc để trống")]
        public string? YouTubeUrl { get; set; }

        [Required(ErrorMessage = "Thứ tự bài giảng là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Thứ tự phải lớn hơn 0")]
        public int LessonOrder { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; }

        // Navigation property
        public Course? Course { get; set; }
    }
}

