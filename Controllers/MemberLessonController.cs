
using GymApi.Models;
using GymApi.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace GymApi.Controllers;

[Route("memberlesson")]
[ApiController]
public class MemberLessonController : ControllerBase
{
    private readonly GymdbContext _context;

    public MemberLessonController(GymdbContext context)
    {
        _context = context;
    }

    // 1. Tag jelentkeztetése egy órára
    [HttpPost("assignLesson")]
    public async Task<IActionResult> AssignLesson(
        [FromBody] MemberLessonDto dto)
    {
        try
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

            if (member == null)
            {
                return StatusCode(404, new
                {
                    message = "A tag nem található!",
                    result = (object?)null
                });
            }

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

            if (lesson == null)
            {
                return StatusCode(404, new
                {
                    message = "Az óra nem található!",
                    result = (object?)null
                });
            }

            // Ellenőrizzük a meglévő kapcsolatot
            bool exists = member.Lessons
                .Any(l => l.Id == dto.LessonId);

            if (exists)
            {
                return StatusCode(409, new
                {
                    message = "A tag már jelentkezett erre az órára!",
                    result = (object?)null
                });
            }

            // Új kapcsolat létrehozása
            member.Lessons.Add(lesson);

            await _context.SaveChangesAsync();

            return StatusCode(201, new
            {
                message = "A jelentkezés sikeres!",
                result = new
                {
                    dto.MemberId,
                    dto.LessonId
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new
            {
                message = "Hiba történt a jelentkezés során!",
                result = ex.Message
            });
        }
    }

    // 2. Jelentkezés törlése
    [HttpDelete("deleteLesson")]
    public async Task<IActionResult> DeleteLesson(
        [FromBody] MemberLessonDto dto)
    {
        try
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

            if (member == null)
            {
                return StatusCode(404, new
                {
                    message = "A tag nem található!",
                    result = (object?)null
                });
            }

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

            if (lesson == null)
            {
                return StatusCode(404, new
                {
                    message = "Az óra nem található!",
                    result = (object?)null
                });
            }

            var existing = member.Lessons
                .FirstOrDefault(l => l.Id == dto.LessonId);

            if (existing == null)
            {
                return StatusCode(409, new
                {
                    message = "Ez a jelentkezés nem létezik!",
                    result = (object?)null
                });
            }

            // Csak az összerendelést töröljük
            member.Lessons.Remove(existing);

            await _context.SaveChangesAsync();

            return StatusCode(200, new
            {
                message = "A jelentkezés sikeresen törölve!",
                result = new
                {
                    dto.MemberId,
                    dto.LessonId
                }
            });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new
            {
                message = "Hiba történt a törlés során!",
                result = ex.Message
            });
        }
    }

    // 3. Összes tag az összes hozzá tartozó órával
    [HttpGet("allMembersAllLessons")]
    public async Task<IActionResult> AllMembersAllLessons()
    {
        try
        {
            var members = await _context.Members
                .Include(m => m.Lessons)
                .AsNoTracking()
                .ToListAsync();

            if (members.Count == 0)
            {
                return StatusCode(404, new
                {
                    message = "Nincsenek tagok az adatbázisban!",
                    result = (object?)null
                });
            }

            var result = members.Select(m => new
            {
                Member = new
                {
                    m.Id,
                    m.Name,
                    m.Email,
                    m.City,
                    m.BirthYear,
                    m.RegTime
                },

                Lessons = m.Lessons.Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Trainer,
                    l.DurationMinutes,
                    l.Level,
                    l.RegTime
                }).ToList()
            }).ToList();

            return StatusCode(200, new
            {
                message = "A tagok és óráik sikeresen lekérdezve!",
                result = result
            });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new
            {
                message = "Hiba történt az adatok lekérdezésekor!",
                result = ex.Message
            });
        }
    }

    // 4. Egy tag összes órájának lekérdezése
    [HttpGet("memberAndLessons")]
    public async Task<IActionResult> MemberAndLessons(
        [FromQuery] Guid id)
    {
        try
        {
            var member = await _context.Members
                .Include(m => m.Lessons)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
            {
                return StatusCode(404, new
                {
                    message = "A tag nem található!",
                    result = (object?)null
                });
            }

            var result = new
            {
                Member = new
                {
                    member.Id,
                    member.Name,
                    member.Email,
                    member.City,
                    member.BirthYear,
                    member.RegTime
                },

                Lessons = member.Lessons.Select(l => new
                {
                    l.Id,
                    l.Name,
                    l.Trainer,
                    l.DurationMinutes,
                    l.Level,
                    l.RegTime
                }).ToList()
            };

            return StatusCode(200, new
            {
                message = "A tag órái sikeresen lekérdezve!",
                result = result
            });
        }
        catch (Exception ex)
        {
            return StatusCode(400, new
            {
                message = "Hiba történt a lekérdezés során!",
                result = ex.Message
            });
        }
    }
}
