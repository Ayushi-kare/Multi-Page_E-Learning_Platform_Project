using EclipseLearning.Models;
   
  namespace EclipseLearning.Repositories.Interfaces
   
  {
   
  public interface ICourseRepository
   
  {
   
  Task<IEnumerable<Course>> GetAllAsync();
   
  Task<Course?> GetByIdAsync(int id);
   
  Task<Course> CreateAsync(Course course);
   
  Task<Course?> UpdateAsync(int id, Course updated);
   
  Task<bool> DeleteAsync(int id);
   
  }
   
  }
