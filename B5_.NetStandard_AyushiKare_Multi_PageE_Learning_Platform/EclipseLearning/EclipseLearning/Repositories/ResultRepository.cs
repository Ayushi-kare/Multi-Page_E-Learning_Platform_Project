using EclipseLearning.Data;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EclipseLearning.Repositories
{
    public class ResultRepository : IResultRepository
    {
        private readonly AppDbContext _db;

        public ResultRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<QuizResult>> GetByUserAsync(int userId)
        {
            return await _db.Results
                .AsNoTracking()
                .Include(r => r.Quiz)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.AttemptDate)
                .ToListAsync();
        }

        public async Task<QuizResult> CreateAsync(QuizResult result)
        {
            _db.Results.Add(result);
            await _db.SaveChangesAsync();
            return result;
        }
    }
}