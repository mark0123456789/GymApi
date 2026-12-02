using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using GymApi.Models.Dtos;

namespace GymApi.Controllers
{
    [Route("api/Lessons")]
    
    [ApiController]
    public class LessonsController : ControllerBase
    {
        
            private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }
            [HttpPost("newLesson")]
            public async Task<IActionResult> NewLesson(
                [FromBody] NewLessonDto dto)
            {
                try
                {
                    Lesson lesson = new Lesson
                    {
                        Id = Guid.NewGuid(),
                        Name = dto.Name,
                        Trainer = dto.Trainer,
                        DurationMinutes = dto.DurationMinutes,
                        Level = dto.Level,
                        RegTime = DateTime.Now
                    };

                    _context.Lessons.Add(lesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(201, new
                    {
                        message = "Az óra sikeresen létrejött!",
                        result = lesson
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(400, new
                    {
                        message = "Hiba történt az óra létrehozásakor!",
                        result = ex.Message
                    });
                }
            }

            [HttpGet("allLesson")]
            public async Task<IActionResult> GetAllLessons()
            {
                try
                {
                    var lessons = await _context.Lessons
                        .AsNoTracking()
                        .ToListAsync();

                    if (lessons.Count == 0)
                    {
                        return StatusCode(404, new
                        {
                            message = "Nincsenek rögzített órák!",
                            result = (object?)null
                        });
                    }

                    return StatusCode(200, new
                    {
                        message = "Az órák sikeresen lekérdezve!",
                        result = lessons
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(400, new
                    {
                        message = "Hiba történt az órák lekérdezésekor!",
                        result = ex.Message
                    });
                }
            }

            [HttpGet("byId")]
            public async Task<IActionResult> GetLessonById(
                [FromQuery] Guid id)
            {
                try
                {
                    var lesson = await _context.Lessons
                        .AsNoTracking()
                        .FirstOrDefaultAsync(l => l.Id == id);

                    if (lesson == null)
                    {
                        return StatusCode(404, new
                        {
                            message = "Nem található ilyen óra!",
                            result = (object?)null
                        });
                    }

                    return StatusCode(200, new
                    {
                        message = "Az óra sikeresen lekérdezve!",
                        result = lesson
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(400, new
                    {
                        message = "Hiba történt az óra keresésekor!",
                        result = ex.Message
                    });
                }
            }

            [HttpPut("update")]
            public async Task<IActionResult> UpdateLesson(
                [FromQuery] Guid id,
                [FromBody] UpdateLessonDto dto)
            {
                try
                {
                    var lesson = await _context.Lessons
                        .FirstOrDefaultAsync(l => l.Id == id);

                    if (lesson == null)
                    {
                        return StatusCode(404, new
                        {
                            message = "A módosítandó óra nem található!",
                            result = (object?)null
                        });
                    }

                    lesson.Name = dto.Name;
                    lesson.Trainer = dto.Trainer;
                    lesson.DurationMinutes = dto.DurationMinutes;
                    lesson.Level = dto.Level;

                    await _context.SaveChangesAsync();

                    return StatusCode(200, new
                    {
                        message = "Az óra sikeresen módosítva!",
                        result = lesson
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(400, new
                    {
                        message = "Hiba történt az óra módosításakor!",
                        result = ex.Message
                    });
                }
            }

            [HttpDelete("deleteLesson")]
            public async Task<IActionResult> DeleteLesson(
                [FromQuery] Guid id)
            {
                try
                {
                    var lesson = await _context.Lessons
                        .FirstOrDefaultAsync(l => l.Id == id);

                    if (lesson == null)
                    {
                        return StatusCode(404, new
                        {
                            message = "A törlendő óra nem található!",
                            result = (object?)null
                        });
                    }

                    _context.Lessons.Remove(lesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(200, new
                    {
                        message = "Az óra sikeresen törölve!",
                        result = lesson
                    });
                }
                catch (Exception ex)
                {
                    return StatusCode(400, new
                    {
                        message = "Hiba történt az óra törlésekor!",
                        result = ex.Message
                    });
                }
            }
        }
    }
