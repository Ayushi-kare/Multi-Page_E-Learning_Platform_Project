using EclipseLearning.Data;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EclipseLearning.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly AppDbContext _db;

        public CourseRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _db.Courses
                .AsNoTracking()
                .Include(c => c.Creator)   // ✅ correct (matches your model)
                .Include(c => c.Lessons)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _db.Courses
                .AsNoTracking()
                .Include(c => c.Creator)   // ✅ correct
                .Include(c => c.Lessons)
                .Include(c => c.Quizzes)   // ✅ correct (exists in model)
                .FirstOrDefaultAsync(c => c.CourseId == id);
        }

        public async Task<Course> CreateAsync(Course course)
        {
            _db.Courses.Add(course);
            await _db.SaveChangesAsync();
            return course;
        }

        public async Task<Course?> UpdateAsync(int id, Course updated)
        {
            var course = await _db.Courses.FindAsync(id);
            if (course == null) return null;

            course.Title = updated.Title;
            course.Description = updated.Description;

            await _db.SaveChangesAsync();
            return course;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _db.Courses.FindAsync(id);
            if (course == null) return false;

            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}