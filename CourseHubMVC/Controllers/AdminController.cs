using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHubMVC.Data;
using CourseHubMVC.Models;
using CourseHubMVC.Models.ViewModels;

namespace CourseHubMVC.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public override void OnActionExecuting(Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            ViewData["Layout"] = "~/Views/Admin/_AdminLayout.cshtml";
        }

        // GET: Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var totalInstructors = await _userManager.GetUsersInRoleAsync("Instructor");
            var totalStudents = await _userManager.GetUsersInRoleAsync("Student");
            var totalCourses = await _context.Courses.CountAsync();
            var totalCategories = await _context.Categories.CountAsync();
            var totalEnrollments = await _context.Enrollments.CountAsync();

            // Top 5 courses by enrollment
            var topCourses = await _context.Courses
                .Include(c => c.Enrollments)
                .Include(c => c.Instructor)
                .OrderByDescending(c => c.Enrollments!.Count)
                .Take(5)
                .Select(c => new { Course = c, EnrollmentCount = c.Enrollments!.Count })
                .ToListAsync();

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalInstructors = totalInstructors.Count;
            ViewBag.TotalStudents = totalStudents.Count;
            ViewBag.TotalCourses = totalCourses;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalEnrollments = totalEnrollments;
            ViewBag.TopCourses = topCourses;

            return View();
        }

        // GET: Admin/Users
        public async Task<IActionResult> Users(string role = "", string search = "", int page = 1, int pageSize = 10)
        {
            var users = _userManager.Users.AsQueryable();

            // Filter by role
            if (!string.IsNullOrEmpty(role))
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(role);
                users = users.Where(u => usersInRole.Contains(u));
            }

            // Search by email, username, or full name
            if (!string.IsNullOrEmpty(search))
            {
                var searchLower = search.ToLower();
                users = users.Where(u => 
                    u.UserName!.ToLower().Contains(searchLower) ||
                    u.Email!.ToLower().Contains(searchLower) ||
                    u.FullName!.ToLower().Contains(searchLower)
                );
            }

            // Get total count before pagination
            var totalUsers = await users.CountAsync();

            // Apply pagination
            var paginatedUsers = await users
                .OrderByDescending(u => u.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Create view model
            var viewModel = new UsersPaginationViewModel
            {
                Users = paginatedUsers,
                SearchTerm = search,
                SelectedRole = role,
                CurrentPage = page,
                PageSize = pageSize,
                TotalUsers = totalUsers
            };

            return View(viewModel);
        }

        // GET: Admin/UserDetail/5
        public async Task<IActionResult> UserDetail(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.UserRoles = roles;

            return View(user);
        }

        // GET: Admin/CreateUser
        public IActionResult CreateUser()
        {
            return View();
        }

        // POST: Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(string fullName, string email, string password, string role)
        {
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                ModelState.AddModelError(string.Empty, "Vui lòng điền đầy đủ thông tin");
                return View();
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                Role = role,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, role);
                TempData["Success"] = "Người dùng được tạo thành công!";
                return RedirectToAction(nameof(Users));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View();
        }

        // GET: Admin/EditUser/5
        public async Task<IActionResult> EditUser(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.UserId = id;
            return View(user);
        }

        // POST: Admin/EditUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(string id, ApplicationUser model)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            user.UserName = model.Email;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Người dùng được cập nhật thành công!";
                return RedirectToAction(nameof(Users));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            ViewBag.UserId = id;
            return View(user);
        }

        // POST: Admin/DeleteUser/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            try
            {
                // Nếu là Instructor, xóa tất cả courses của họ trước
                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains("Instructor"))
                {
                    var courses = await _context.Courses.Where(c => c.InstructorId == id).ToListAsync();

                    foreach (var course in courses)
                    {
                        // Xóa lessons trước
                        var lessons = await _context.Lessons.Where(l => l.CourseId == course.CourseId).ToListAsync();
                        _context.Lessons.RemoveRange(lessons);

                        // Xóa enrollments
                        var enrollments = await _context.Enrollments.Where(e => e.CourseId == course.CourseId).ToListAsync();
                        _context.Enrollments.RemoveRange(enrollments);

                        // Xóa course
                        _context.Courses.Remove(course);
                    }

                    await _context.SaveChangesAsync();
                }

                // Xóa user
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    TempData["Success"] = "Người dùng và dữ liệu liên quan được xóa thành công!";
                    return RedirectToAction(nameof(Users));
                }

                foreach (var error in result.Errors)
                {
                    TempData["Error"] = error.Description;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Lỗi khi xóa người dùng: {ex.Message}";
            }

            return RedirectToAction(nameof(Users));
        }

        // GET: Admin/Categories
        public async Task<IActionResult> Categories()
        {
            return View(await _context.Categories.ToListAsync());
        }

        // GET: Admin/CreateCategory
        public IActionResult CreateCategory()
        {
            return View();
        }

        // POST: Admin/CreateCategory
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category model)
        {
            if (ModelState.IsValid)
            {
                _context.Categories.Add(model);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Danh mục được tạo thành công!";
                return RedirectToAction(nameof(Categories));
            }

            return View(model);
        }

        // GET: Admin/EditCategory/5
        public async Task<IActionResult> EditCategory(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            ViewBag.CategoryId = id;
            return View(category);
        }

        // POST: Admin/EditCategory/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(int id, Category model)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                category.CategoryName = model.CategoryName;
                category.Description = model.Description;

                _context.Categories.Update(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Danh mục được cập nhật thành công!";
                return RedirectToAction(nameof(Categories));
            }

            ViewBag.CategoryId = id;
            return View(category);
        }

        // POST: Admin/DeleteCategory/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Courses)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            if (category.Courses?.Count > 0)
            {
                TempData["Error"] = "Không thể xóa danh mục có chứa khóa học!";
                return RedirectToAction(nameof(Categories));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Danh mục được xóa thành công!";
            return RedirectToAction(nameof(Categories));
        }
    }
}
