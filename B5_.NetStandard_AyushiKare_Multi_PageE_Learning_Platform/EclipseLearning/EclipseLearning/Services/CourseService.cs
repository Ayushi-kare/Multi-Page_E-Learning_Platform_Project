using AutoMapper;
using EclipseLearning.DTOs;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using EclipseLearning.Services.Interfaces;

namespace EclipseLearning.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        private readonly IMapper _mapper;

        public CourseService(ICourseRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            var courses = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            var c = await _repo.GetByIdAsync(id);
            return c == null ? null : _mapper.Map<CourseDto>(c);
        }

        public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
        {
            var course = _mapper.Map<Course>(dto);
            var created = await _repo.CreateAsync(course);
            return _mapper.Map<CourseDto>(created);
        }

        public async Task<CourseDto?> UpdateAsync(int id, UpdateCourseDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            var model = _mapper.Map<Course>(existing);

            if (dto.Title != null)
                model.Title = dto.Title;

            if (dto.Description != null)
                model.Description = dto.Description;

            var updated = await _repo.UpdateAsync(id, model);
            return updated == null ? null : _mapper.Map<CourseDto>(updated);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repo.DeleteAsync(id);
        }
    }
}