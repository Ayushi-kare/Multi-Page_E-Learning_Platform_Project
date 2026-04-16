namespace EclipseLearning.DTOs
   
  {
   
  public class ResultDto
   
  {
   
  public int ResultId { get; set; }
   
  public int UserId { get; set; }
   
  public int QuizId { get; set; }
   
  public string QuizTitle { get; set; } = string.Empty;
   
  public int Score { get; set; }
   
  public int TotalQuestions { get; set; }
   
  public int Percent { get; set; }
   
  public string Grade { get; set; } = string.Empty;
   
  public DateTime AttemptDate { get; set; }
   
  }
   
  }
   
