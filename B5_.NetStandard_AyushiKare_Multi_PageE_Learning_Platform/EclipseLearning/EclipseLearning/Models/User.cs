 using System.ComponentModel.DataAnnotations;
   
  namespace EclipseLearning.Models
   
  {
   
  public class User
   
  {
   
  [Key]
   
  public int UserId { get; set; }
   
  [Required, MaxLength(100)]
   
  public string FullName { get; set; } = string.Empty;
   
  [Required, MaxLength(200), EmailAddress]
   
  public string Email { get; set; } = string.Empty;
   
  [Required]
   
  public string PasswordHash { get; set; } = string.Empty;
   
  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
   
  // Navigation
   
  public ICollection<Course> Courses { get; set; } = new
  List<Course>();
   
  public ICollection<QuizResult> Results { get; set; } = new
  List<QuizResult>();
   
  }
   
  }
