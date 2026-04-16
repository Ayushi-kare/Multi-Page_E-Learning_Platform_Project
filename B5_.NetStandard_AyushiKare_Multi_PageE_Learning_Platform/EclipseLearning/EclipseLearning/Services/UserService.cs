using AutoMapper;
using EclipseLearning.DTOs;
using EclipseLearning.Models;
using EclipseLearning.Repositories.Interfaces;
using EclipseLearning.Services.Interfaces;
using BCrypt.Net;

namespace EclipseLearning.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;

        public UserService(IUserRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllAsync()
        {
            var users = await _repo.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var u = await _repo.GetByIdAsync(id);
            return u == null ? null : _mapper.Map<UserDto>(u);
        }

        public async Task<UserDto?> LoginAsync(LoginUserDto dto)
        {
            var user = await _repo.GetByEmailAsync(dto.Email);

            if (user == null) return null;

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return null;

            return _mapper.Map<UserDto>(user);
        }

        public async Task<UserDto> RegisterAsync(RegisterUserDto dto)
        {
            var existing = await _repo.GetByEmailAsync(dto.Email);

            if (existing != null)
                throw new InvalidOperationException("Email already registered.");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            var created = await _repo.CreateAsync(user);
            return _mapper.Map<UserDto>(created);
        }

        public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return null;

            var model = new User
            {
                FullName = dto.FullName ?? existing.FullName,
                Email = dto.Email ?? existing.Email
            };

            var updated = await _repo.UpdateAsync(id, model);
            return updated == null ? null : _mapper.Map<UserDto>(updated);
        }
    }
}