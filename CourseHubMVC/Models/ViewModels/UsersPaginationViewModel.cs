using CourseHubMVC.Models;
using System.Collections.Generic;

namespace CourseHubMVC.Models.ViewModels
{
    public class UsersPaginationViewModel
    {
        public List<ApplicationUser> Users { get; set; } = new();
        public string SearchTerm { get; set; } = "";
        public string SelectedRole { get; set; } = "";
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalUsers { get; set; }
        public int TotalPages => (TotalUsers + PageSize - 1) / PageSize;
    }
}
