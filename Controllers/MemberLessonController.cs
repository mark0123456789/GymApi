using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Controllers
{
    [Route("api/MemberLesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        [HttpPost("/assignLesson")]
        public IActionResult AssignLesson()
        {
            return Ok("Lesson Assigned");
        }
        [HttpDelete("/deleteLesson")]
        public IActionResult DeleteLesson()
        {
            return Ok("Lesson Deleted");
        }
        [HttpGet("/allMembersAllLessons")]
        public IActionResult GetAllMembersAllLessons()
        {
            return Ok("All Members and Lessons");
        }
        [HttpGet("/memberAndLessons/{id}")]
        public IActionResult GetMemberAndLessons(int id)
        {
            return Ok("Member and Lessons");
        }
    }
}
