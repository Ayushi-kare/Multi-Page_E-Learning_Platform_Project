using AutoMapper;
using EclipseLearning.DTOs;
using EclipseLearning.Repositories.Interfaces;
using EclipseLearning.Services.Interfaces;

namespace EclipseLearning.Services
{
    public class ResultService : IResultService
    {
        private readonly IResultRepository _repo;
        private readonly IMapper _mapper;

        public ResultService(IResultRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ResultDto>> GetByUserAsync(int userId)
        {
            var results = await _repo.GetByUserAsync(userId);
            return _mapper.Map<IEnumerable<ResultDto>>(results);
        }
    }
}