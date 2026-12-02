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
        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson(
            [FromBody] MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members
                    .FirstOrDefaultAsync(m => m.Id == dto.MemberId);

                if (member == null)
                {
                    return StatusCode(404, new
                    {
                        message = "A megadott tag nem található!",
                        result = (object?)null
                    });
                }
                var lesson = await _context.Lessons
                    .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

                if (lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "A megadott óra nem található!",
                        result = (object?)null
                    });
                }
                var existing = await _context.Memberlessons
                    .FirstOrDefaultAsync(ml =>
                        ml.MemberId == dto.MemberId &&
                        ml.LessonId == dto.LessonId);

                if (existing != null)
                {
                    return StatusCode(409, new
                    {
                        message = "A tag már jelentkezett erre az órára!",
                        result = (object?)null
                    });
                }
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
                return StatusCode(400, new
                {
                    message = "Hiba történt a jelentkezés során!",
                    result = ex.Message
                });
            }
        }
        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson(
            [FromBody] MemberLessonDto dto)
        {
            try
            {
                var member = await _context.Members
                    .AnyAsync(m => m.Id == dto.MemberId);

                if (!member)
                {
                    return StatusCode(404, new
                    {
                        message = "A megadott tag nem található!",
                        result = (object?)null
                    });
                }
                var lesson = await _context.Lessons
                    .AnyAsync(l => l.Id == dto.LessonId);

                if (!lesson)
                {
                    return StatusCode(404, new
                    {
                        message = "A megadott óra nem található!",
                        result = (object?)null
                    });
                }
                var memberlesson = await _context.Memberlessons
                    .FirstOrDefaultAsync(ml =>
                        ml.MemberId == dto.MemberId &&
                        ml.LessonId == dto.LessonId);

                if (memberlesson == null)
                {
                    return StatusCode(409, new
                    {
                        message = "Ez a jelentkezés nem létezik!",
                        result = (object?)null
                    });
                }

                _context.Memberlessons.Remove(memberlesson);
                await _context.SaveChangesAsync();

                return StatusCode(200, new
                {
                    message = "A jelentkezés sikeresen törölve!",
                    result = memberlesson
                });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new
                {
                    message = "Hiba történt a jelentkezés törlésekor!",
                    result = ex.Message
                });
            }
        }
        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await _context.Members
                    .AsNoTracking()
                    .ToListAsync();

                var memberlessons = await _context.Memberlessons
                    .AsNoTracking()
                    .Include(ml => ml.Member)
                    .Include(ml => ml.Lesson)
                    .ToListAsync();

                var result = members.Select(member => new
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

                    Lessons = memberlessons
                        .Where(ml => ml.MemberId == member.Id)
                        .Select(ml => new
                        {
                            ml.Lesson.Id,
                            ml.Lesson.Name,
                            ml.Lesson.Trainer,
                            ml.Lesson.DurationMinutes,
                            ml.Lesson.Level,
                            ml.Lesson.RegTime
                        })
                        .ToList()
                }).ToList();

                if (result.Count == 0)
                {
                    return StatusCode(404, new
                    {
                        message = "Nincsenek tagok az adatbázisban!",
                        result = (object?)null
                    });
                }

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
        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(
            [FromQuery] Guid id)
        {
            try
            {
                var member = await _context.Members
                    .AsNoTracking()
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (member == null)
                {
                    return StatusCode(404, new
                    {
                        message = "A megadott tag nem található!",
                        result = (object?)null
                    });
                }

                var lessons = await _context.Memberlessons
                    .AsNoTracking()
                    .Where(ml => ml.MemberId == id)
                    .Include(ml => ml.Lesson)
                    .Select(ml => new
                    {
                        ml.Lesson.Id,
                        ml.Lesson.Name,
                        ml.Lesson.Trainer,
                        ml.Lesson.DurationMinutes,
                        ml.Lesson.Level,
                        ml.Lesson.RegTime
                    })
                    .ToListAsync();

                return StatusCode(200, new
                {
                    message = "A tag órái sikeresen lekérdezve!",
                    result = new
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
                        Lessons = lessons
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new
                {
                    message = "Hiba történt a tag óráinak lekérdezésekor!",
                    result = ex.Message
                });
            }
        }
    }
}

