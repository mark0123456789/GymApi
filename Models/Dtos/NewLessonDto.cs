using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GymApi.Models.Dtos
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewLessonDto : ControllerBase
    {
        public string Name { get; set; } = null!;

        public string Trainer { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public int Level { get; set; }

    }
}
