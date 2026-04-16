using System.ComponentModel.DataAnnotations;
   
  using System.ComponentModel.DataAnnotations.Schema;
   
  namespace EclipseLearning.Models
   
  {
   
  public class Quiz
   
  {
   
  [Key]
   
  public int QuizId { get; set; }
   
  public int CourseId { get; set; }
   
  [Required, MaxLength(200)]
   
  public string Title { get; set; } = string.Empty;
   
  // Navigation
   
  [ForeignKey("CourseId")]
   
  public Course? Course { get; set; }
   
  public ICollection<Question> Questions { get; set; } = new
  List<Question>();
   
  }
   
  }
