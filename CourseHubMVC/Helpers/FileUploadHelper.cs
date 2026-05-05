namespace CourseHubMVC.Helpers
{
    public static class FileUploadHelper
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
        private const long MaxFileSize = 2097152; // 2MB

        public static bool IsValidImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            // Check file size
            if (file.Length > MaxFileSize)
                return false;

            // Check file extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return false;

            // Check MIME type
            var validMimeTypes = new[] { "image/jpeg", "image/png", "image/jpg" };
            if (!validMimeTypes.Contains(file.ContentType))
                return false;

            return true;
        }

        public static string GetUploadError(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return "Vui lòng chọn một tệp.";

            if (file.Length > MaxFileSize)
                return "Kích thước tệp vượt quá 2MB.";

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
                return "Chỉ hỗ trợ các tệp JPG, JPEG, PNG.";

            return "Tệp không hợp lệ.";
        }
    }
}
