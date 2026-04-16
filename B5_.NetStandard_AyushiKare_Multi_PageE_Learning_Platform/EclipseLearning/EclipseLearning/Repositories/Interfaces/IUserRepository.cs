 using EclipseLearning.Models;
   
  namespace EclipseLearning.Repositories.Interfaces
   
  {
   
  public interface IUserRepository
   
  {
   
  Task<IEnumerable<User>> GetAllAsync();
   
  Task<User?> GetByIdAsync(int id);
   
  Task<User?> GetByEmailAsync(string email);
   
  Task<User> CreateAsync(User user);
   
  Task<User?> UpdateAsync(int id, User updated);
   
  }
   
  }
