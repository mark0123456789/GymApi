using GymApi.Models;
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
        [HttpGet("/byId/{id}")]
        public IActionResult GetLessonById(int id)
        {
            return Ok("Lesson by Id");
        }
        [HttpPut("update/{id}")]
        public IActionResult UpdateLesson(int id)
        {
            return Ok("Lesson Updated");
        }
        [HttpDelete("/DeleteLesson/{id}")]
        public IActionResult DeleteLesson(int id)
        {
            return Ok("Lesson Deleted");
        }
    }
}
