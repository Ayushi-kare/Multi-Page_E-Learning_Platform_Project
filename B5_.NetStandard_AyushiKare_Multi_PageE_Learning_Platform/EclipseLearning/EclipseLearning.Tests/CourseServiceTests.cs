 using AutoMapper;
  using EclipseLearning.DTOs;
  using EclipseLearning.Mappings;
  using EclipseLearning.Models;
  using EclipseLearning.Repositories.Interfaces;
  using EclipseLearning.Services;
  using Moq;
  using Xunit;
   
  namespace EclipseLearning.Tests
  {
      // REQ 1: Course CRUD  |  REQ 3: LINQ filtering
      public class CourseServiceTests
      {
          private readonly IMapper                 _mapper;
          private readonly Mock<ICourseRepository> _repoMock;
          private readonly CourseService           _service;
   
          public CourseServiceTests()
          {
              var config = new MapperConfiguration(cfg =>
                  cfg.AddProfile<MappingProfile>());
              _mapper   = config.CreateMapper();
              _repoMock = new Mock<ICourseRepository>();
              _service  = new CourseService(_repoMock.Object, _mapper);
          }
   
          // ── REQ 1: CRUD ──────────────────────────────────────────
   
          [Fact]
          public async Task GetAllAsync_ReturnsAllCourses()
          {
              _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>
              {
                  new Course { CourseId = 1, Title = "HTML", Description = "Web basics", CreatedBy = 1 },
  new Course { CourseId = 2, Title = "CSS",  Description = "Styling",    CreatedBy = 1 }
              });
   
              var result = await _service.GetAllAsync();
   
              Assert.Equal(2, result.Count());
          }
   
          [Fact]
          public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
          {
              _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Course?)null);
   
              var result = await _service.GetByIdAsync(999);
   
              Assert.Null(result);
          }
   
          [Fact]
          public async Task CreateAsync_ReturnsCourseDto()
          {
              var dto    = new CreateCourseDto { Title = "JS", Description = "Dynamic", CreatedBy = 1 };
              var course = new Course          { CourseId = 3, Title = "JS", Description = "Dynamic", CreatedBy = 1 };
              _repoMock.Setup(r => r.CreateAsync(It.IsAny<Course>())).ReturnsAsync(course);
   
              var result = await _service.CreateAsync(dto);
   
              Assert.Equal("JS", result.Title);
              Assert.Equal(3,    result.CourseId);
          }
       [Fact]
          public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
          {
              _repoMock.Setup(r => r.DeleteAsync(999)).ReturnsAsync(false);
   
              var result = await _service.DeleteAsync(999);
   
              Assert.False(result);
          }
   
          // ── REQ 3: LINQ filtering ────────────────────────────────
   
          [Fact]
          public async Task LinqFilter_CoursesWithHTMLInTitle()
          {
              _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>
              {
                  new Course { CourseId = 1, Title = "HTML Fundamentals" },
                  new Course { CourseId = 2, Title = "CSS Styling"       }
              });
   
              var all      = await _service.GetAllAsync();
              var filtered = all.Where(c => c.Title.Contains("HTML")).ToList();
   
              Assert.Single(filtered);
              Assert.Equal("HTML Fundamentals", filtered[0].Title);
          }
   
          [Fact]
          public async Task LinqOrderBy_CoursesSortedByTitle()
          {
              _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Course>
              {
                  new Course { CourseId = 1, Title = "JavaScript" },
                  new Course { CourseId = 2, Title = "CSS"        },
                  new Course { CourseId = 3, Title = "HTML"       }
              });
   
              var all     = await _service.GetAllAsync();
              var ordered = all.OrderBy(c => c.Title).ToList();
   
              Assert.Equal("CSS",        ordered[0].Title);
              Assert.Equal("HTML",       ordered[1].Title);
Assert.Equal("JavaScript", ordered[2].Title);
          }
      }
  }
