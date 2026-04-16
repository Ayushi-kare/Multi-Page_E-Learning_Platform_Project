 using EclipseLearning.Models;
   
  namespace EclipseLearning.Repositories.Interfaces
   
  {
   
  public interface IQuizRepository
   
  {
   
  Task<IEnumerable<Quiz>> GetByCourseAsync(int courseId);
   
  Task<Quiz?> GetByIdAsync(int id);
   
  Task<Quiz> CreateAsync(Quiz quiz);
   
  Task<IEnumerable<Question>> GetQuestionsAsync(int quizId);
   
  Task<Question> AddQuestionAsync(Question question);
   
  }
   
  }
   
