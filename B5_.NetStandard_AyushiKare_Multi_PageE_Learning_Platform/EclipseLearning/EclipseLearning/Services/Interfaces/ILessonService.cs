 using EclipseLearning.DTOs;
   
  namespace EclipseLearning.Services.Interfaces
   
  {
   
  public interface ILessonService
   
  {
   
  Task<IEnumerable<LessonDto>> GetByCourseAsync(int courseId);
   
  Task<LessonDto> CreateAsync(CreateLessonDto dto);
   
  Task<LessonDto?> UpdateAsync(int id, UpdateLessonDto dto);
   
  Task<bool> DeleteAsync(int id);
   
  }
   
  }
