using EclipseLearning.Data;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EclipseLearning.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _db.Users
                .AsNoTracking()
                .OrderBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == id);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _db.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User> CreateAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UpdateAsync(int id, User updated)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return null;

            if (!string.IsNullOrWhiteSpace(updated.FullName))
                user.FullName = updated.FullName;

            if (!string.IsNullOrWhiteSpace(updated.Email))
                user.Email = updated.Email;

            await _db.SaveChangesAsync();
            return user;
        }
    }
}