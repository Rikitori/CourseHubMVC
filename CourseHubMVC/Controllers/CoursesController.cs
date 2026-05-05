using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHubMVC.Data;
using CourseHubMVC.Models;

namespace CourseHubMVC.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CoursesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Courses
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? categoryId, string searchTerm = "", int page = 1, int pageSize = 6)
        {
            var courses = _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Include(c => c.Enrollments)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                courses = courses.Where(c => c.CategoryId == categoryId);
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                courses = courses.Where(c => c.CourseName.Contains(searchTerm) || c.Description.Contains(searchTerm));
            }

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchTerm = searchTerm;

            // Pagination
            var totalCourses = await courses.CountAsync();
            var totalPages = (totalCourses + pageSize - 1) / pageSize;

            var paginatedCourses = await courses
                .OrderByDescending(c => c.CreatedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.TotalCourses = totalCourses;
            ViewBag.PageSize = pageSize;

            return View(paginatedCourses);
        }

        // GET: Courses/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Category)
                .Include(c => c.Lessons.OrderBy(l => l.LessonOrder))
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(m => m.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            // Check if current user is enrolled
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var userRoles = await _userManager.GetRolesAsync(user);
                ViewBag.UserRole = userRoles.FirstOrDefault() ?? "Student";

                var enrollment = await _context.Enrollments
                    .FirstOrDefaultAsync(e => e.StudentId == user.Id && e.CourseId == id);
                ViewBag.IsEnrolled = enrollment != null;
            }
            else
            {
                ViewBag.IsEnrolled = false;
                ViewBag.UserRole = "Anonymous";
            }

            return View(course);
        }

        // POST: Courses/Enroll/5
        [HttpPost]
        [Authorize(Roles = "Student")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Enroll(int courseId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // Check if already enrolled
            var existingEnrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == user.Id && e.CourseId == courseId);

            if (existingEnrollment != null)
            {
                TempData["Error"] = "Bạn đã đăng ký khóa học này rồi!";
                return RedirectToAction("Details", new { id = courseId });
            }

            var enrollment = new Enrollment
            {
                StudentId = user.Id,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Đăng ký khóa học thành công!";
            return RedirectToAction("Details", new { id = courseId });
        }

        // GET: Courses/MyCourses
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> MyCourses()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var enrollments = await _context.Enrollments
                .Where(e => e.StudentId == user.Id)
                .Include(e => e.Course)
                .ThenInclude(c => c.Instructor)
                .Include(e => e.Course)
                .ThenInclude(c => c.Category)
                .ToListAsync();

            return View(enrollments);
        }

        // GET: Courses/Learn/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Learn(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Lessons.OrderBy(l => l.LessonOrder))
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == user.Id && e.CourseId == id);

            if (enrollment == null)
            {
                return Forbid();
            }

            return View(course);
        }

        // GET: Courses/ViewLesson/5
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> ViewLesson(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lesson = await _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.LessonId == id);

            if (lesson == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.StudentId == user.Id && e.CourseId == lesson.CourseId);

            if (enrollment == null)
            {
                return Forbid();
            }

            var allLessons = await _context.Lessons
                .Where(l => l.CourseId == lesson.CourseId)
                .OrderBy(l => l.LessonOrder)
                .ToListAsync();

            ViewBag.AllLessons = allLessons;

            return View(lesson);
        }
    }
}
