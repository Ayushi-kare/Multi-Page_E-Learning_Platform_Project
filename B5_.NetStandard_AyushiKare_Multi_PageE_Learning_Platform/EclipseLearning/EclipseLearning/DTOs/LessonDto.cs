 using System.ComponentModel.DataAnnotations;
   
  namespace EclipseLearning.DTOs
   
  {
   
  public class LessonDto
   
  {
   
  public int LessonId { get; set; }
   
  public int CourseId { get; set; }
   
  public string Title { get; set; } = string.Empty;
   
  public string Content { get; set; } = string.Empty;
   
  public int OrderIndex { get; set; }
   
  }
   
  public class CreateLessonDto
   
  {
   
  [Required]
   
  public int CourseId { get; set; }
   
  [Required, MaxLength(200)]
   
  public string Title { get; set; } = string.Empty;
   
  public string Content { get; set; } = string.Empty;
   
  public int OrderIndex { get; set; }
   
  }
   
  public class UpdateLessonDto
   
  {
   
  [MaxLength(200)]
   
  public string? Title { get; set; }
   
  public string? Content { get; set; }
   
  public int? OrderIndex { get; set; }
   
  }
   
  }
   
