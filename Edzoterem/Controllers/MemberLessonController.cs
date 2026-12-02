using Edzoterem.Models;
using Edzoterem.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Edzoterem.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext _context;

        public MemberLessonController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == assignLessonDto.MemberId);

                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == assignLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás megadott ertek", result = (object?)null });
                }

                if (member.Lessons.Any(l => l.Id == assignLessonDto.LessonId))
                {
                    return StatusCode(409, new { message = "Ez az össszerendeles mar letezik", result = (object?)null });
                }

                member.Lessons.Add(lesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeres összerendeles", result = assignLessonDto });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] AssignLessonDto assignLessonDto)
        {
            try
            {
                var member = await _context.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == assignLessonDto.MemberId);
                var lesson = await _context.Lessons.FirstOrDefaultAsync(l => l.Id == assignLessonDto.LessonId);

                if (member is null || lesson is null)
                {
                    return StatusCode(404, new { message = "Hibás adat", result = (object?)null });
                }

                var existingLesson = member.Lessons.FirstOrDefault(l => l.Id == assignLessonDto.LessonId);

                if (existingLesson is null)
                {
                    return StatusCode(409, new { message = "Nincs ilyen összerendeles", result = (object?)null });
                }

                member.Lessons.Remove(existingLesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new { message = "Sikeresen törölve", result = assignLessonDto });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }
        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var membersWithLessons = await EntityFrameworkQueryableExtensions.ToListAsync(
                    _context.Members
                        .Include(m => m.Lessons)
                        .Select(m => new
                        {
                            m.Id,m.Name,m.Email,m.City,m.BirthYear,m.RegTime,
                            Lessons = m.Lessons.Select(l => new
                            {
                                l.Id,l.Name,l.Trainer,l.DurationMinutes,l.Level,l.RegTime
                            })
                        })
                );

                if (membersWithLessons is not null)
                {
                    return StatusCode(200, new { message = "Lekérdezve", result = membersWithLessons });
                }

                return StatusCode(400, new { message = "Hiba", result = membersWithLessons });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }
        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members
                    .Include(m => m.Lessons)
                    .Where(m => m.Id == id)
                    .Select(m => new
                    {
                        m.Id,m.Name,m.Email,m.City,m.BirthYear,m.RegTime,
                        Lessons = m.Lessons.Select(l => new { l.Id, l.Name, l.Trainer, l.DurationMinutes, l.Level, l.RegTime })
                    })
                    .SingleOrDefaultAsync();

                if (member is not null)
                {
                    return StatusCode(200, new { message = "Lekérdezve", result = member });
                }

                return StatusCode(404, new { message = "Nincs találat", result = member });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message, result = (object?)null });
            }
        }

    }
}
