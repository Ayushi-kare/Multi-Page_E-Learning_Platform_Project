 using EclipseLearning.DTOs;
   
  namespace EclipseLearning.Services.Interfaces
   
  {
   
  public interface IUserService
   
  {
   
  Task<IEnumerable<UserDto>> GetAllAsync();
   
  Task<UserDto?> GetByIdAsync(int id);
   
  Task<UserDto?> LoginAsync(LoginUserDto dto);
   
  Task<UserDto> RegisterAsync(RegisterUserDto dto);
   
  Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto);
   
  }
   
  }
