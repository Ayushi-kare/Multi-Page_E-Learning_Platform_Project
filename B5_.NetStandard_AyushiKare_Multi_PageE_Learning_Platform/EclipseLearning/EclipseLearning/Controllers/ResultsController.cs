using EclipseLearning.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EclipseLearning.Controllers
{
    [ApiController]
    [Route("api/results")]
    public class ResultsController : ControllerBase
    {
        private readonly IResultService _svc;

        public ResultsController(IResultService svc)
        {
            _svc = svc;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var results = await _svc.GetByUserAsync(userId);
            return Ok(results);
        }
    }
}