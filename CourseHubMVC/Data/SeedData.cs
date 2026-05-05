using CourseHubMVC.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CourseHubMVC.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Create roles
            await CreateRolesAsync(roleManager);

            // Create users
            await CreateUsersAsync(userManager);

            // If data already exists, return
            if (context.Categories.Any())
                return;

            // Create categories
            var categories = new[]
            {
                new Category { CategoryName = "Lập Trình", Description = "Các khóa học về lập trình" },
                new Category { CategoryName = "Thiết Kế", Description = "Các khóa học về thiết kế đồ họa" },
                new Category { CategoryName = "Marketing", Description = "Các khóa học về marketing kỹ thuật số" },
                new Category { CategoryName = "Quản Lý", Description = "Các khóa học về quản lý dự án" },
                new Category { CategoryName = "Kinh Doanh", Description = "Các khóa học về kinh doanh" }
            };

            foreach (var category in categories)
            {
                context.Categories.Add(category);
            }
            await context.SaveChangesAsync();

            // Get instructors
            var instructors = await userManager.GetUsersInRoleAsync("Instructor");
            var instructorList = instructors.ToList();

            // Course data with uploaded image paths
            var courseData = new[]
            {
                ("C# OOP Cơ Bản", "Khóa học về Object-Oriented Programming với C#", 0, "/uploads/courses/ffcf90b9-0bb3-4d35-aa2c-48b701fa6080_CS_OPP.png"),
                ("C# ASP.NET Core MVC", "Xây dựng ứng dụng web với ASP.NET Core MVC", 0, "/uploads/courses/f8e5f6ca-161d-4892-a398-b708bbe8f49f_6b2c038e92fa3e06d3421b481726300f.png"),
                ("C# Entity Framework", "Làm việc với cơ sở dữ liệu sử dụng EF Core", 0, "/uploads/courses/2233387d-2be2-4b76-8a4f-48f13b41c997_118834163-ec6da000-b8b9-11eb-98dc-5e604c11e79f.png"),
                ("JavaScript ES6+", "Học JavaScript hiện đại với ES6 features", 1, "/uploads/courses/b09d23d0-5443-4db7-8db5-b09f3817e621_1694890545257.png"),
                ("React JS Basics", "Khóa học React từ cơ bản đến nâng cao", 1, "/uploads/courses/ad98c30a-131e-4a5f-a0d0-de74353d32d9_reactjs-basics.jpg"),
                ("Vue.js Framework", "Xây dựng ứng dụng với Vue.js", 1, "/uploads/courses/08e4e700-29f2-4d68-bd49-9a368b277278_Vue-js.png"),
                ("Figma UI Design", "Thiết kế giao diện với Figma", 2, "/uploads/courses/16148331-f160-45c3-a733-9471dd054d42_731c4c2edc4b8bebd11de0982bc7b922.jpg"),
                ("Adobe XD Tutorial", "Học Adobe XD cho UX/UI design", 2, "/uploads/courses/b241fffa-2118-4ac3-8315-4f0bc5a24de8_maxresdefault.jpg"),
                ("Web Design Responsive", "Tạo website responsive với CSS", 2, "/uploads/courses/eac438d1-5301-4cdf-baf2-65abaaef28c7_responsive-web-design-why-its-crucial-for-your-website-success-scaled.jpg"),
                ("Digital Marketing SEO", "Tối ưu hóa website cho SEO", 3, "/uploads/courses/bafb8680-e781-4a7b-ba06-c86c869e4a1a_seo-techniques-in-digital-marketing.jpg"),
                ("Facebook Ads Marketing", "Quảng cáo trên Facebook hiệu quả", 3, "/uploads/courses/05e21ccf-5180-4403-8e40-0e3da7c5028e_R.png"),
                ("Email Marketing Campaign", "Chiến dịch email marketing chuyên nghiệp", 3, "/uploads/courses/b9d8412f-0d6c-4cf4-acf6-a50889da5907_63bd8ffa1303422a4653bc4d_email-marketing-strategies.png"),
                ("Project Management", "Quản lý dự án agile", 4, "/uploads/courses/9af4e24c-9afc-4216-b063-61efc32399c8_iStock-844535646.jpg"),
                ("Leadership Skills", "Phát triển kỹ năng lãnh đạo", 4, "/uploads/courses/59a9aa69-bd93-42aa-80d1-ff1595a724f5_51937601808_1d46c8ffe2_b.jpg"),
                ("Business Strategy", "Xây dựng chiến lược kinh doanh", 4, "/uploads/courses/ef330ecd-f468-4f0f-bc5f-84304c97ae66_2023_08_Corporate-Strategy-1.jpg")
            };

            var courses = new List<Course>();
            int categoryIndex = 0;
            for (int i = 0; i < courseData.Length; i++)
            {
                var (name, desc, instructorIndex, imageUrl) = courseData[i];
                if (i > 0 && i % 3 == 0)
                    categoryIndex++;

                var course = new Course
                {
                    CourseName = name,
                    Description = desc,
                    InstructorId = instructorList[instructorIndex].Id,
                    CategoryId = categories[categoryIndex].CategoryId,
                    ImageUrl = imageUrl,
                    CreatedDate = DateTime.Now
                };

                courses.Add(course);
                context.Courses.Add(course);
            }
            await context.SaveChangesAsync();

            // Create lessons (3-5 lessons per course)
            var lessonTitles = new[]
            {
                "Giới Thiệu",
                "Khái Niệm Cơ Bản",
                "Ví Dụ Thực Tế",
                "Bài Tập",
                "Tổng Kết"
            };

            foreach (var course in courses)
            {
                int lessonCount = new Random().Next(3, 6);
                for (int i = 0; i < lessonCount; i++)
                {
                    var lesson = new Lesson
                    {
                        CourseId = course.CourseId,
                        LessonTitle = $"{lessonTitles[i]} - {course.CourseName}",
                        Content = $"Nội dung bài giảng {i + 1} cho khóa học {course.CourseName}",
                        YouTubeUrl = "https://www.youtube.com/embed/dQw4w9WgXcQ",
                        LessonOrder = i + 1,
                        CreatedDate = DateTime.Now
                    };
                    context.Lessons.Add(lesson);
                }
            }
            await context.SaveChangesAsync();

            // Get all students
            var students = await userManager.GetUsersInRoleAsync("Student");
            var studentList = students.ToList();

            // Create enrollments
            var random = new Random();
            foreach (var student in studentList)
            {
                int enrollmentCount = random.Next(2, 5);
                var enrolledCourses = new HashSet<int>();

                for (int i = 0; i < enrollmentCount; i++)
                {
                    int courseId;
                    do
                    {
                        courseId = courses[random.Next(courses.Count)].CourseId;
                    } while (enrolledCourses.Contains(courseId));

                    enrolledCourses.Add(courseId);

                    var enrollment = new Enrollment
                    {
                        StudentId = student.Id,
                        CourseId = courseId,
                        EnrollmentDate = DateTime.Now.AddDays(-random.Next(0, 30))
                    };
                    context.Enrollments.Add(enrollment);
                }
            }
            await context.SaveChangesAsync();
        }

        private static async Task CreateRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Instructor", "Student" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task CreateUsersAsync(UserManager<ApplicationUser> userManager)
        {
            // Create Admin
            var admin = new ApplicationUser
            {
                UserName = "admin@coursehub.com",
                Email = "admin@coursehub.com",
                FullName = "Quản Trị Viên",
                Role = "Admin",
                EmailConfirmed = true,
                ProfilePictureUrl = "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=150&h=150&fit=crop"
            };

            if (await userManager.FindByEmailAsync(admin.Email) == null)
            {
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Create 5 Instructors with profile pictures
            var instructorData = new[]
            {
                ("Nguyễn Văn A", "instructor1@coursehub.com", "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150&h=150&fit=crop"),
                ("Trần Thị B", "instructor2@coursehub.com", "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=150&h=150&fit=crop"),
                ("Lê Văn C", "instructor3@coursehub.com", "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=150&h=150&fit=crop"),
                ("Phạm Thị D", "instructor4@coursehub.com", "https://images.unsplash.com/photo-1502685382441-d63f42a30428?w=150&h=150&fit=crop"),
                ("Đỗ Văn E", "instructor5@coursehub.com", "https://images.unsplash.com/photo-1507509573332-cf3d7a3a0e48?w=150&h=150&fit=crop")
            };

            foreach (var (name, email, profileUrl) in instructorData)
            {
                var instructor = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = name,
                    Role = "Instructor",
                    EmailConfirmed = true,
                    ProfilePictureUrl = profileUrl
                };

                if (await userManager.FindByEmailAsync(email) == null)
                {
                    await userManager.CreateAsync(instructor, "Instructor@123");
                    await userManager.AddToRoleAsync(instructor, "Instructor");
                }
            }

            // Create 50 Students with profile pictures
            var studentProfileImages = new[]
            {
                "https://images.unsplash.com/photo-1494690108377-be9c29b29330?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1438761681033-6461ffad8d80?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1502685382441-d63f42a30428?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1507509573332-cf3d7a3a0e48?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1506794778202-cad84cf45f1d?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1517256673139-c1a1fb0ce5d1?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1491528323269-13c574b1371e?w=150&h=150&fit=crop",
                "https://images.unsplash.com/photo-1508003516284-37e0f2b1a63a?w=150&h=150&fit=crop"
            };

            for (int i = 1; i <= 50; i++)
            {
                var student = new ApplicationUser
                {
                    UserName = $"student{i}@coursehub.com",
                    Email = $"student{i}@coursehub.com",
                    FullName = $"Học Viên {i}",
                    Role = "Student",
                    EmailConfirmed = true,
                    ProfilePictureUrl = studentProfileImages[(i - 1) % studentProfileImages.Length]
                };

                if (await userManager.FindByEmailAsync(student.Email) == null)
                {
                    await userManager.CreateAsync(student, "Student@123");
                    await userManager.AddToRoleAsync(student, "Student");
                }
            }
        }
    }
}