using EclipseLearning.Data;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EclipseLearning.Repositories
{
    public class QuizRepository : IQuizRepository
    {
        private readonly AppDbContext _db;

        public QuizRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Quiz>> GetByCourseAsync(int courseId)
        {
            return await _db.Quizzes
                .AsNoTracking()
                .Include(q => q.Questions)
                .Where(q => q.CourseId == courseId)
                .ToListAsync();
        }

        public async Task<Quiz?> GetByIdAsync(int id)
        {
            return await _db.Quizzes
                .AsNoTracking()
                .Include(q => q.Questions)
                .FirstOrDefaultAsync(q => q.QuizId == id);
        }

        public async Task<Quiz> CreateAsync(Quiz quiz)
        {
            _db.Quizzes.Add(quiz);
            await _db.SaveChangesAsync();
            return quiz;
        }

        public async Task<IEnumerable<Question>> GetQuestionsAsync(int quizId)
        {
            return await _db.Questions
                .AsNoTracking()
                .Where(q => q.QuizId == quizId)
                .ToListAsync();
        }

        public async Task<Question> AddQuestionAsync(Question question)
        {
            _db.Questions.Add(question);
            await _db.SaveChangesAsync();
            return question;
        }
    }
}