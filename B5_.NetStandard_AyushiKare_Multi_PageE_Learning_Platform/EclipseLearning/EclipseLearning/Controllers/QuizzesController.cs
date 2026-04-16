using EclipseLearning.DTOs;
using EclipseLearning.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EclipseLearning.Controllers
{
    [ApiController]
    [Route("api")]
    public class QuizzesController : ControllerBase
    {
        private readonly IQuizService _svc;

        public QuizzesController(IQuizService svc)
        {
            _svc = svc;
        }

        [HttpGet("quizzes/{courseId}")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var quizzes = await _svc.GetByCourseAsync(courseId);
            return Ok(quizzes);
        }

        [HttpPost("quizzes")]
        public async Task<IActionResult> Create([FromBody] CreateQuizDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _svc.CreateAsync(dto);
            return Created("", created);
        }

        [HttpGet("quizzes/{quizId}/questions")]
        public async Task<IActionResult> GetQuestions(int quizId)
        {
            var questions = await _svc.GetQuestionsAsync(quizId);
            return Ok(questions);
        }

        [HttpPost("questions")]
        public async Task<IActionResult> AddQuestion([FromBody] CreateQuestionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _svc.AddQuestionAsync(dto);
            return Created("", created);
        }

        [HttpPost("quizzes/{quizId}/submit")]
        public async Task<IActionResult> Submit(int quizId, [FromBody] QuizSubmitDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _svc.SubmitAsync(quizId, dto);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}