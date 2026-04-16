using System.ComponentModel.DataAnnotations;
   
  using System.ComponentModel.DataAnnotations.Schema;
   
  namespace EclipseLearning.Models
   
  {
   
  public class Question
   
  {
   
  [Key]
   
  public int QuestionId { get; set; }
   
  public int QuizId { get; set; }
   
  [Required]
   
  public string QuestionText { get; set; } = string.Empty;
   
  [Required] public string OptionA { get; set; } = string.Empty;
   
  [Required] public string OptionB { get; set; } = string.Empty;
   
  [Required] public string OptionC { get; set; } = string.Empty;
   
  [Required] public string OptionD { get; set; } = string.Empty;
   
  [Required]
   
  public string CorrectAnswer { get; set; } = string.Empty; //"A","B","C","D"
   
  // Navigation
   
  [ForeignKey("QuizId")]
   
  public Quiz? Quiz { get; set; }
   
  }
   
  }
   
