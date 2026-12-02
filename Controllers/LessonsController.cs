using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [Route("api/Lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        [HttpPost("/NewLesson")]
        public IActionResult NewLesson()
        {
            return Ok("New Lesson");
        }
        [HttpGet("/AllLessons")]
        public IActionResult GetAllLessons()
        {
            return Ok("All Lessons");
        }
        [HttpGet("/byId?id=")]
        public IActionResult GetLessonById()
        {
            return Ok("Lesson by Id");
        }
        [HttpPut("update?id=")]
        public IActionResult UpdateLesson()
        {
            return Ok("Lesson Updated");
        }
        [HttpDelete("/DeleteLesson?Id=")]
        public IActionResult DeleteLesson()
        {
            return Ok("Lesson Deleted");
        }
    }
}
