 using EclipseLearning.Models;
  using Xunit;
   
  namespace EclipseLearning.Tests
  {
      // REQ 3: LINQ filtering — in-memory list tests, no mocks needed
      public class LinqTests
      {
          private readonly List<Course> _courses = new()
          {
              new Course { CourseId = 1, Title = "HTML Fundamentals", CreatedBy = 1, CreatedAt = new DateTime(2026,1,1) },
              new Course { CourseId = 2, Title = "CSS Styling",        CreatedBy = 1, CreatedAt = new DateTime(2026,2,1) },
              new Course { CourseId = 3, Title = "JavaScript Basics",  CreatedBy = 2, CreatedAt = new DateTime(2026,3,1) },
              new Course { CourseId = 4, Title = "Python Basics",      CreatedBy = 2, CreatedAt = new DateTime(2026,4,1) },
          };
   
          private readonly List<QuizResult> _results = new()
          {
              new QuizResult { ResultId = 1, UserId = 1, Score = 5, TotalQuestions = 5 },
              new QuizResult { ResultId = 2, UserId = 1, Score = 3, TotalQuestions = 5 },
              new QuizResult { ResultId = 3, UserId = 2, Score = 4, TotalQuestions = 5 },
          };
   
          [Fact]
          public void Where_FilterByTitleContains_ReturnsMatchingCourses()
          {
              var result = _courses.Where(c => c.Title.Contains("Basics")).ToList();
   
              Assert.Equal(2, result.Count);
              Assert.Contains(result, c => c.Title == "JavaScript Basics");
              Assert.Contains(result, c => c.Title == "Python Basics");
          }
   
          [Fact]
          public void Where_FilterByCreatedBy_ReturnsOnlyThatUsersCourses()
          {
              var result = _courses.Where(c => c.CreatedBy == 2).ToList();
   
              Assert.Equal(2, result.Count);
              Assert.All(result, c => Assert.Equal(2, c.CreatedBy));
          }
   
          [Fact]
          public void OrderBy_Title_ReturnsCoursesSortedAscending()
          {
              var ordered = _courses.OrderBy(c => c.Title).ToList();
   
              Assert.Equal("CSS Styling",       ordered[0].Title);
              Assert.Equal("HTML Fundamentals", ordered[1].Title);
              Assert.Equal("JavaScript Basics", ordered[2].Title);
              Assert.Equal("Python Basics",     ordered[3].Title);
          }
   
          [Fact]
          public void GroupBy_CreatedBy_GroupsCoursesCorrectly()
          {
              var groups    = _courses.GroupBy(c => c.CreatedBy).ToList();
              var user1Group = groups.First(g => g.Key == 1);
              var user2Group = groups.First(g => g.Key == 2);
   
              Assert.Equal(2, groups.Count);
              Assert.Equal(2, user1Group.Count());
              Assert.Equal(2, user2Group.Count());
          }
   
          [Fact]
          public void Skip_Take_ReturnsCorrectPage()
          {
              // Page 2: skip first 2, take next 2
              var page2 = _courses.Skip(2).Take(2).ToList();
   
              Assert.Equal(2,                  page2.Count);
              Assert.Equal("JavaScript Basics", page2[0].Title);
              Assert.Equal("Python Basics",     page2[1].Title);
          }
   
          [Fact]
          public void Max_Score_ReturnsHighestScore()
          {
              var max = _results.Where(r => r.UserId == 1).Max(r => r.Score);
   
              Assert.Equal(5, max);
          }
      }
  }
