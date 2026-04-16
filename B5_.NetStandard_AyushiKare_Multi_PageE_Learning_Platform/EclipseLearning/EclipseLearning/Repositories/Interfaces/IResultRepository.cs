 using EclipseLearning.Models;
   
  namespace EclipseLearning.Repositories.Interfaces
   
  {
   
  public interface IResultRepository
   
  {
   
  Task<IEnumerable<QuizResult>> GetByUserAsync(int userId);
   
  Task<QuizResult> CreateAsync(QuizResult result);
   
  }
   
  }
   
