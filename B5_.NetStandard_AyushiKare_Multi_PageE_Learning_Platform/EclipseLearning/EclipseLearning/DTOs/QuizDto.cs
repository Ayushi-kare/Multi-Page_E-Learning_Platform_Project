using System.ComponentModel.DataAnnotations;
   
  namespace EclipseLearning.DTOs
   
  {
   
  public class QuizDto
   
  {
   
  public int QuizId { get; set; }
   
  public int CourseId { get; set; }
   
  public string Title { get; set; } = string.Empty;
   
  public int QuestionCount { get; set; }
   
  }
   
  public class CreateQuizDto
   
  {
   
  [Required]
   
  public int CourseId { get; set; }
   
  [Required, MaxLength(200)]
   
  public string Title { get; set; } = string.Empty;
   
  }
   
  public class QuestionDto
   
  {
   
  public int QuestionId { get; set; }
   
  public int QuizId { get; set; }
   
  public string QuestionText { get; set; } = string.Empty;
   
  public string OptionA { get; set; } = string.Empty;
   
  public string OptionB { get; set; } = string.Empty;
   
  public string OptionC { get; set; } = string.Empty;
   
  public string OptionD { get; set; } = string.Empty;
   
  // CorrectAnswer intentionally excluded from client DTO
   
  }
   
  public class CreateQuestionDto
   
  {
   
  [Required] public int QuizId { get; set; }
   
  [Required] public string QuestionText { get; set; } = string.Empty;
   
  [Required] public string OptionA { get; set; } = string.Empty;
   
  [Required] public string OptionB { get; set; } = string.Empty;
   
  [Required] public string OptionC { get; set; } = string.Empty;
   
  [Required] public string OptionD { get; set; } = string.Empty;
   
  [Required] public string CorrectAnswer { get; set; } = string.Empty;
   
  }
   
  public class QuizSubmitDto
   
  {
   
  [Required] public int UserId { get; set; }
   
  [Required] public Dictionary<int, string> Answers { get; set; } =
  new(); // QuestionId -> Answer ("A","B","C","D")
   
  }
   
  public class QuizResultDto
   
  {
   
  public int Score { get; set; }
   
  public int Total { get; set; }
   
  public int Percent { get; set; }
   
  public string Grade { get; set; } = string.Empty;
   
  }
   
  }
