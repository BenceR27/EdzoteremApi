using Edzoterem.Models;
using Edzoterem.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem.Controllers
{
    [Route("lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("newLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto dto)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };

                await _context.Lessons.AddAsync(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(201, new { message = "Sikeres hozzaadas!", result = lesson });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message, result = "Sikertelen hozzaadas!" });
            }
        }

        [HttpGet("allLesson")]
        public async Task<IActionResult> AllLesson()
        {
            try
            {
                var lessons = await EntityFrameworkQueryableExtensions.ToListAsync(_context.Lessons);

                if (lessons is not null)
                {
                    return StatusCode(200, new { message = "Sikeres lekerdezes", result = lessons });
                }

                return StatusCode(400, new { message = "Hiba", result = lessons });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpGet("byId")]
        public async Task<IActionResult> LessonById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.SingleOrDefaultAsync(l => l.Id == id);

                if (lesson is not null)
                {
                    return StatusCode(200, new { message = "Sikeres lekérdezés", result = lesson });
                }

                return StatusCode(404, new { message = "Nincs találat", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateLesson([FromQuery] Guid id, [FromBody] UpdateLessonDto updateLessonDto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == id);

                if (lesson is not null)
                {
                    lesson.Name = updateLessonDto.Name;
                    lesson.Trainer = updateLessonDto.Trainer;
                    lesson.DurationMinutes = updateLessonDto.DurationMinutes;
                    lesson.Level = updateLessonDto.Level;

                    _context.Lessons.Update(lesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(200, new { message = "Frissítve", result = lesson });
                }

                return StatusCode(404, new { message = "Nincs találat", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }
        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await _context.Lessons.FindAsync(id);

                if (lesson is not null)
                {
                    _context.Lessons.Remove(lesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(200, new { message = "SIkeree torles", result = lesson });
                }

                return StatusCode(404, new { message = "Nincs ilyen lesson", result = lesson });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }
    }
}
