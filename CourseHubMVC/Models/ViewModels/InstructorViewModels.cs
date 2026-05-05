using System.ComponentModel.DataAnnotations;

namespace CourseHubMVC.Models.ViewModels
{
    public class CreateCourseViewModel
    {
        [Required(ErrorMessage = "Tên khóa học là bắt buộc")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "Tên khóa học phải từ 10 đến 200 ký tự")]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mô tả là bắt buộc")]
        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        public int CategoryId { get; set; }

        [Display(Name = "Hình Ảnh")]
        public IFormFile? ImageFile { get; set; }
    }

    public class CreateLessonViewModel
    {
        [Required(ErrorMessage = "Tiêu đề bài giảng là bắt buộc")]
        [StringLength(200)]
        public string LessonTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nội dung là bắt buộc")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Link Video YouTube")]
        [RegularExpression(@"(https?://)?(www\.)?(youtube|youtu)\.(com|be)/.*", 
            ErrorMessage = "Vui lòng nhập link YouTube hợp lệ")]
        public string? YouTubeUrl { get; set; }

        [Required(ErrorMessage = "Thứ tự bài giảng là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Thứ tự phải lớn hơn 0")]
        public int LessonOrder { get; set; }
    }
}
