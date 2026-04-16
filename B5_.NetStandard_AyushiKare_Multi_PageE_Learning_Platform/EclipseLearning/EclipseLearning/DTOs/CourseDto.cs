 using System.ComponentModel.DataAnnotations;
   
  namespace EclipseLearning.DTOs
   
  {
   
  public class CourseDto
   
  {
   
  public int CourseId { get; set; }
   
  public string Title { get; set; } = string.Empty;
   
  public string Description { get; set; } = string.Empty;
   
  public int CreatedBy { get; set; }
   
  public string CreatorName { get; set; } = string.Empty;
   
  public DateTime CreatedAt { get; set; }
   
  public int LessonCount { get; set; }
   
  }
   
  public class CreateCourseDto
   
  {
   
  [Required, MaxLength(200)]
   
  public string Title { get; set; } = string.Empty;
   
  [MaxLength(1000)]
   
  public string Description { get; set; } = string.Empty;
   
  [Required]
   
  public int CreatedBy { get; set; }
   
  }
   
  public class UpdateCourseDto
   
  {
   
  [MaxLength(200)]
   
  public string? Title { get; set; }
   
  [MaxLength(1000)]
   
  public string? Description { get; set; }
   
  }
   
  }
