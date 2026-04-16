 using EclipseLearning.DTOs;
   
  namespace EclipseLearning.Services.Interfaces
   
  {
   
  public interface IQuizService
   
  {
   
  Task<IEnumerable<QuizDto>> GetByCourseAsync(int courseId);
   
  Task<QuizDto> CreateAsync(CreateQuizDto dto);
   
  Task<IEnumerable<QuestionDto>> GetQuestionsAsync(int quizId);
   
  Task<QuestionDto> AddQuestionAsync(CreateQuestionDto dto);
   
  Task<QuizResultDto> SubmitAsync(int quizId, QuizSubmitDto dto);
   
  }
   
  }
   
