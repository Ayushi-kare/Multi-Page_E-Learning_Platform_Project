 using System.ComponentModel.DataAnnotations;
   
  using System.ComponentModel.DataAnnotations.Schema;
   
  namespace EclipseLearning.Models
   
  {
   
  public class Lesson
   
  {
   
  [Key]
   
  public int LessonId { get; set; }
   
  public int CourseId { get; set; }
   
  [Required, MaxLength(200)]
   
  public string Title { get; set; } = string.Empty;
   
  public string Content { get; set; } = string.Empty;
   
  public int OrderIndex { get; set; }
   
  // Navigation
   
  [ForeignKey("CourseId")]
   
  public Course? Course { get; set; }
   
  }
   
  }
