using AutoMapper;
using EclipseLearning.DTOs;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using EclipseLearning.Services.Interfaces;

namespace EclipseLearning.Services
{
    public class LessonService : ILessonService
    {
        private readonly ILessonRepository _repo;
        private readonly IMapper _mapper;

        public LessonService(ILessonRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LessonDto>> GetByCourseAsync(int courseId)
        {
            var lessons = await _repo.GetByCourseAsync(courseId);
            return _mapper.Map<IEnumerable<LessonDto>>(lessons);
        }

        public async Task<LessonDto> CreateAsync(CreateLessonDto dto)
        {
            var lesson = _mapper.Map<Lesson>(dto);
            var created = await _repo.CreateAsync(lesson);
            return _mapper.Map<LessonDto>(created);
        }

        public async Task<LessonDto?> UpdateAsync(int id, UpdateLessonDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            var model = _mapper.Map<Lesson>(existing);

            if (dto.Title != null)
                model.Title = dto.Title;

            if (dto.Content != null)
                model.Content = dto.Content;

            if (dto.OrderIndex != null)
                model.OrderIndex = dto.OrderIndex.Value;

            var updated = await _repo.UpdateAsync(id, model);
            return updated == null ? null : _mapper.Map<LessonDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}