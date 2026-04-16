 using System.ComponentModel.DataAnnotations;
   
  using System.ComponentModel.DataAnnotations.Schema;
   
  namespace EclipseLearning.Models
   
  {
   
  public class QuizResult
   
  {
   
  [Key]
   
  public int ResultId { get; set; }
   
  public int UserId { get; set; }
   
  public int QuizId { get; set; }
   
  public int Score { get; set; }
   
  public int TotalQuestions { get; set; }
   
  public DateTime AttemptDate { get; set; } = DateTime.UtcNow;
   
  // Navigation
   
  [ForeignKey("UserId")]
   
  public User? User { get; set; }
   
  [ForeignKey("QuizId")]
   
  public Quiz? Quiz { get; set; }
   
  }
   
  }
