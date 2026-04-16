using EclipseLearning.DTOs;
using EclipseLearning.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EclipseLearning.Controllers
{
    [ApiController]
    [Route("api")]
    public class LessonsController : ControllerBase
    {
        private readonly ILessonService _svc;

        public LessonsController(ILessonService svc)
        {
            _svc = svc;
        }

        [HttpGet("courses/{courseId}/lessons")]
        public async Task<IActionResult> GetByCourse(int courseId)
        {
            var lessons = await _svc.GetByCourseAsync(courseId);
            return Ok(lessons);
        }

        [HttpPost("lessons")]
        public async Task<IActionResult> Create([FromBody] CreateLessonDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _svc.CreateAsync(dto);
            return Created("", created);
        }

        [HttpPut("lessons/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLessonDto dto)
        {
            var updated = await _svc.UpdateAsync(id, dto);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("lessons/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _svc.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}