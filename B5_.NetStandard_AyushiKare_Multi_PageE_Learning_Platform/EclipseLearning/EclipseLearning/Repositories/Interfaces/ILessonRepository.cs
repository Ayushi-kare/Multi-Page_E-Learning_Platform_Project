 using EclipseLearning.Models;
   
  namespace EclipseLearning.Repositories.Interfaces
   
  {
   
  public interface ILessonRepository
   
  {
   
  Task<IEnumerable<Lesson>> GetByCourseAsync(int courseId);
   
  Task<Lesson?> GetByIdAsync(int id);
   
  Task<Lesson> CreateAsync(Lesson lesson);
   
  Task<Lesson?> UpdateAsync(int id, Lesson updated);
   
  Task<bool> DeleteAsync(int id);
   
  }
   
  }
