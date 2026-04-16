using EclipseLearning.Models;
using BCrypt.Net;

namespace EclipseLearning.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            if (db.Users.Any()) return;

            var users = new[]
            {
                new User
                {
                    FullName = "Ayushi Kare",
                    Email = "ayushi@gmail.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Rahul Sharma",
                    Email = "rahul@gmail.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    CreatedAt = DateTime.UtcNow
                },
                new User
                {
                    FullName = "Admin User",
                    Email = "admin@eclipse.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    CreatedAt = DateTime.UtcNow
                }
            };

            db.Users.AddRange(users);
            db.SaveChanges();

            var courses = new[]
            {
                new Course
                {
                    Title = "HTML Fundamentals",
                    Description = "Learn how to structure websites using HTML.",
                    CreatedBy = users[0].UserId,
                    CreatedAt = DateTime.UtcNow
                },
                new Course
                {
                    Title = "CSS Styling",
                    Description = "Design modern responsive websites.",
                    CreatedBy = users[0].UserId,
                    CreatedAt = DateTime.UtcNow
                },
                new Course
                {
                    Title = "JavaScript Basics",
                    Description = "Add dynamic behaviour to web pages.",
                    CreatedBy = users[0].UserId,
                    CreatedAt = DateTime.UtcNow
                }
            };

            db.Courses.AddRange(courses);
            db.SaveChanges();

            var lessons = new List<Lesson>
            {
                new Lesson { CourseId = courses[0].CourseId, Title = "Introduction to HTML", Content = "HTML basics...", OrderIndex = 1 },
                new Lesson { CourseId = courses[0].CourseId, Title = "HTML Tags", Content = "Common tags...", OrderIndex = 2 },
                new Lesson { CourseId = courses[0].CourseId, Title = "Forms", Content = "Form elements...", OrderIndex = 3 },
                new Lesson { CourseId = courses[0].CourseId, Title = "Semantic HTML", Content = "Semantic tags...", OrderIndex = 4 },

                new Lesson { CourseId = courses[1].CourseId, Title = "Selectors", Content = "CSS selectors...", OrderIndex = 1 },
                new Lesson { CourseId = courses[1].CourseId, Title = "Flexbox", Content = "Flexbox layout...", OrderIndex = 2 },
                new Lesson { CourseId = courses[1].CourseId, Title = "Grid Layout", Content = "CSS Grid...", OrderIndex = 3 },
                new Lesson { CourseId = courses[1].CourseId, Title = "Responsive Design", Content = "Media queries...", OrderIndex = 4 },

                new Lesson { CourseId = courses[2].CourseId, Title = "Variables", Content = "JS variables...", OrderIndex = 1 },
                new Lesson { CourseId = courses[2].CourseId, Title = "Functions", Content = "JS functions...", OrderIndex = 2 },
                new Lesson { CourseId = courses[2].CourseId, Title = "DOM Manipulation", Content = "DOM API...", OrderIndex = 3 },
                new Lesson { CourseId = courses[2].CourseId, Title = "Events", Content = "Event listeners...", OrderIndex = 4 }
            };

            db.Lessons.AddRange(lessons);
            db.SaveChanges();

            var quizzes = new[]
            {
                new Quiz { CourseId = courses[0].CourseId, Title = "HTML Quiz" },
                new Quiz { CourseId = courses[1].CourseId, Title = "CSS Quiz" },
                new Quiz { CourseId = courses[2].CourseId, Title = "JavaScript Quiz" }
            };

            db.Quizzes.AddRange(quizzes);
            db.SaveChanges();

            var questions = new List<Question>
            {
                new Question { QuizId = quizzes[0].QuizId, QuestionText = "What does HTML stand for?", OptionA = "Hyper Text Markup Language", OptionB = "High Text Machine Language", OptionC = "Hyper Tabular Markup Language", OptionD = "None", CorrectAnswer = "A" },
                new Question { QuizId = quizzes[0].QuizId, QuestionText = "Which tag creates a hyperlink?", OptionA = "<link>", OptionB = "<a>", OptionC = "<href>", OptionD = "<url>", CorrectAnswer = "B" },

                new Question { QuizId = quizzes[1].QuizId, QuestionText = "Which CSS property changes text color?", OptionA = "font-style", OptionB = "background", OptionC = "color", OptionD = "display", CorrectAnswer = "C" },
                new Question { QuizId = quizzes[1].QuizId, QuestionText = "Which CSS layout uses rows and columns?", OptionA = "Flexbox", OptionB = "Grid", OptionC = "Float", OptionD = "Block", CorrectAnswer = "B" },

                new Question { QuizId = quizzes[2].QuizId, QuestionText = "Which language runs in the browser?", OptionA = "Java", OptionB = "C", OptionC = "JavaScript", OptionD = "Python", CorrectAnswer = "C" },
                new Question { QuizId = quizzes[2].QuizId, QuestionText = "Which HTML tag is used for JavaScript?", OptionA = "<script>", OptionB = "<js>", OptionC = "<javascript>", OptionD = "<code>", CorrectAnswer = "A" }
            };

            db.Questions.AddRange(questions);
            db.SaveChanges();
        }
    }
}