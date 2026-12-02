using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GymApi.Models;
using GymApi.Models.Dtos;

namespace GymApi.Controllers
{
    [Route("api/MemberLesson")]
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
                    // Megnézzük, létezik-e a tag
                    var member = await _context.Members
                        .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                    if (member == null)
                    {
                        return NotFound(new
                        {
                            message = "A megadott tag nem található!",
                            result = (object?)null
                        });
                    }

                    // Megnézzük, létezik-e az óra
                    var lesson = await _context.Lessons
                        .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

                    if (lesson == null)
                    {
                        return NotFound(new
                        {
                            message = "A megadott óra nem található!",
                            result = (object?)null
                        });
                    }

                    // Ellenőrizzük, hogy létezik-e már a kapcsolat
                    var existing = await _context.Memberlessons
                        .FirstOrDefaultAsync(ml =>
                            ml.MemberId == dto.MemberId &&
                            ml.LessonId == dto.LessonId);

                    if (existing != null)
                    {
                        return Conflict(new
                        {
                            message = "A tag már jelentkezett erre az órára!",
                            result = (object?)null
                        });
                    }

                    // Új kapcsolat létrehozása
                    Memberlesson memberlesson = new Memberlesson
                    {
                        MemberId = dto.MemberId,
                        LessonId = dto.LessonId
                    };

                    _context.Memberlessons.Add(memberlesson);
                    await _context.SaveChangesAsync();

                    return StatusCode(201, new
                    {
                        message = "A tag sikeresen jelentkezett az órára!",
                        result = memberlesson
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(new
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
                    // Tag ellenőrzése
                    var member = await _context.Members
                        .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                    if (member == null)
                    {
                        return NotFound(new
                        {
                            message = "A megadott tag nem található!",
                            result = (object?)null
                        });
                    }

                    // Óra ellenőrzése
                    var lesson = await _context.Lessons
                        .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

                    if (lesson == null)
                    {
                        return NotFound(new
                        {
                            message = "A megadott óra nem található!",
                            result = (object?)null
                        });
                    }

                    // Kapcsolat keresése
                    var memberlesson = await _context.Memberlessons
                        .FirstOrDefaultAsync(ml =>
                            ml.MemberId == dto.MemberId &&
                            ml.LessonId == dto.LessonId);

                    if (memberlesson == null)
                    {
                        return Conflict(new
                        {
                            message = "A tag nem jelentkezett erre az órára!",
                            result = (object?)null
                        });
                    }

                    _context.Memberlessons.Remove(memberlesson);
                    await _context.SaveChangesAsync();

                    return Ok(new
                    {
                        message = "A jelentkezés sikeresen törölve!",
                        result = memberlesson
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(new
                    {
                        message = "Hiba történt a jelentkezés törlésekor!",
                        result = ex.Message
                    });
                }
            }

            // 3. Összes tag és a hozzájuk tartozó órák
            [HttpGet("allMembersAllLessons")]
            public async Task<IActionResult> AllMembersAllLessons()
            {
                try
                {
                    var memberlessons = await _context.Memberlessons
                        .Include(ml => ml.Member)
                        .Include(ml => ml.Lesson)
                        .ToListAsync();

                    var result = memberlessons.Select(ml => new
                    {
                        Member = ml.Member,
                        Lesson = ml.Lesson
                    }).ToList();

                    if (result.Count == 0)
                    {
                        return NotFound(new
                        {
                            message = "Nincsenek jelentkezések!",
                            result = (object?)null
                        });
                    }

                    return Ok(new
                    {
                        message = "A tagok és óráik sikeresen lekérdezve!",
                        result = result
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(new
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
                    // Megnézzük, létezik-e a tag
                    var member = await _context.Members.FirstOrDefaultAsync(m => m.Id == id);

                    if (member == null)
                    {
                        return NotFound(new
                        {
                            message = "A megadott tag nem található!",
                            result = (object?)null
                        });
                    }

                    // Lekérjük a tag óráit
                    var lessons = await _context.Memberlessons
                        .Where(ml => ml.MemberId == id)
                        .Include(ml => ml.Lesson)
                        .Select(ml => ml.Lesson)
                        .ToListAsync();

                    return Ok(new
                    {
                        message = "A tag órái sikeresen lekérdezve!",
                        result = new
                        {
                            Member = member,
                            Lessons = lessons
                        }
                    });
                }
                catch (Exception ex)
                {
                    return BadRequest(new
                    {
                        message = "Hiba történt a tag óráinak lekérdezésekor!",
                        result = ex.Message
                    });
                }
            }
        }
    }
