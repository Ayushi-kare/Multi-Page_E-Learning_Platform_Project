using EclipseLearning.DTOs;
   
  namespace EclipseLearning.Services.Interfaces
   
  {
   
  public interface IResultService
   
  {
   
  Task<IEnumerable<ResultDto>> GetByUserAsync(int userId);
   
  }
   
  }
