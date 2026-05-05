using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourseHubMVC.Data;
using CourseHubMVC.Models;
using CourseHubMVC.Models.ViewModels;
using CourseHubMVC.Helpers;

namespace CourseHubMVC.Controllers
{
    [Authorize(Roles = "Instructor")]
    public class InstructorCoursesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public InstructorCoursesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: InstructorCourses
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var courses = await _context.Courses
                .Where(c => c.InstructorId == user.Id)
                .Include(c => c.Category)
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .ToListAsync();

            return View(courses);
        }

        // GET: InstructorCourses/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            return View();
        }

        // POST: InstructorCourses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCourseViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Auth");
                }

                var course = new Course
                {
                    CourseName = model.CourseName,
                    Description = model.Description,
                    CategoryId = model.CategoryId,
                    InstructorId = user.Id,
                    CreatedDate = DateTime.Now
                };

                // Handle image upload
                if (model.ImageFile != null)
                {
                    if (!FileUploadHelper.IsValidImage(model.ImageFile))
                    {
                        ModelState.AddModelError("ImageFile", FileUploadHelper.GetUploadError(model.ImageFile));
                        var availableCategories = await _context.Categories.ToListAsync();
                        ViewBag.Categories = availableCategories;
                        return View(model);
                    }

                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/courses");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }
                    
                    course.ImageUrl = "/uploads/courses/" + uniqueFileName;
                }
                else
                {
                    course.ImageUrl = "https://via.placeholder.com/300x200?text=" + Uri.EscapeDataString(course.CourseName);
                }

                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Khóa học được tạo thành công!";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            return View(model);
        }

        // GET: InstructorCourses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (course.InstructorId != user?.Id)
            {
                return Forbid();
            }

            var model = new CreateCourseViewModel
            {
                CourseName = course.CourseName,
                Description = course.Description,
                CategoryId = course.CategoryId
            };

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            ViewBag.CurrentImage = course.ImageUrl;
            ViewBag.CourseId = course.CourseId;

            return View(model);
        }

        // POST: InstructorCourses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateCourseViewModel model)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (course.InstructorId != user?.Id)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                course.CourseName = model.CourseName;
                course.Description = model.Description;
                course.CategoryId = model.CategoryId;
                course.UpdatedDate = DateTime.Now;

                // Handle image upload
                if (model.ImageFile != null)
                {
                    if (!FileUploadHelper.IsValidImage(model.ImageFile))
                    {
                        ModelState.AddModelError("ImageFile", FileUploadHelper.GetUploadError(model.ImageFile));
                        var categoriesError = await _context.Categories.ToListAsync();
                        ViewBag.Categories = categoriesError;
                        ViewBag.CurrentImage = course.ImageUrl;
                        ViewBag.CourseId = course.CourseId;
                        return View(model);
                    }

                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads/courses");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.ImageFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImageFile.CopyToAsync(fileStream);
                    }
                    
                    course.ImageUrl = "/uploads/courses/" + uniqueFileName;
                }

                _context.Courses.Update(course);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Khóa học được cập nhật thành công!";
                return RedirectToAction(nameof(Index));
            }

            var categories = await _context.Categories.ToListAsync();
            ViewBag.Categories = categories;
            ViewBag.CurrentImage = course.ImageUrl;
            ViewBag.CourseId = course.CourseId;

            return View(model);
        }

        // POST: InstructorCourses/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Lessons)
                .Include(c => c.Enrollments)
                .FirstOrDefaultAsync(c => c.CourseId == id);

            if (course == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (course.InstructorId != user?.Id)
            {
                return Forbid();
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Khóa học được xóa thành công!";
            return RedirectToAction(nameof(Index));
        }

        // GET: InstructorCourses/Lessons/5
        public async Task<IActionResult> Lessons(int? id)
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
            if (course.InstructorId != user?.Id)
            {
                return Forbid();
            }

            ViewBag.CourseId = id;
            return View(course.Lessons);
        }

        // GET: InstructorCourses/CreateLesson/5
        public IActionResult CreateLesson(int courseId)
        {
            ViewBag.CourseId = courseId;
            return View();
        }

        // POST: InstructorCourses/CreateLesson/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateLesson(int courseId, CreateLessonViewModel model)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (course.InstructorId != user?.Id)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                var lesson = new Lesson
                {
                    CourseId = courseId,
                    LessonTitle = model.LessonTitle,
                    Content = model.Content,
                    YouTubeUrl = model.YouTubeUrl,
                    LessonOrder = model.LessonOrder,
                    CreatedDate = DateTime.Now
                };

                _context.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Bài giảng được tạo thành công!";
                return RedirectToAction(nameof(Lessons), new { id = courseId });
            }

            ViewBag.CourseId = courseId;
            return View(model);
        }

        // GET: InstructorCourses/EditLesson/5
        public async Task<IActionResult> EditLesson(int? id)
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
            if (lesson.Course?.InstructorId != user?.Id)
            {
                return Forbid();
            }

            var model = new CreateLessonViewModel
            {
                LessonTitle = lesson.LessonTitle,
                Content = lesson.Content,
                YouTubeUrl = lesson.YouTubeUrl,
                LessonOrder = lesson.LessonOrder
            };

            ViewBag.CourseId = lesson.CourseId;
            ViewBag.LessonId = lesson.LessonId;

            return View(model);
        }

        // POST: InstructorCourses/EditLesson/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditLesson(int id, CreateLessonViewModel model)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.LessonId == id);

            if (lesson == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (lesson.Course?.InstructorId != user?.Id)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                lesson.LessonTitle = model.LessonTitle;
                lesson.Content = model.Content;
                lesson.YouTubeUrl = model.YouTubeUrl;
                lesson.LessonOrder = model.LessonOrder;
                lesson.UpdatedDate = DateTime.Now;

                _context.Lessons.Update(lesson);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Bài giảng được cập nhật thành công!";
                return RedirectToAction(nameof(Lessons), new { id = lesson.CourseId });
            }

            ViewBag.CourseId = lesson.CourseId;
            ViewBag.LessonId = lesson.LessonId;

            return View(model);
        }

        // POST: InstructorCourses/DeleteLesson/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteLesson(int id)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.LessonId == id);

            if (lesson == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (lesson.Course?.InstructorId != user?.Id)
            {
                return Forbid();
            }

            int courseId = lesson.CourseId;
            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Bài giảng được xóa thành công!";
            return RedirectToAction(nameof(Lessons), new { id = courseId });
        }
    }
}
