using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace GymApi.Models;

public partial class Memberlesson
{
    public Guid MemberId { get; set; }

    public Guid LessonId { get; set; }


    public virtual Lesson Lesson { get; set; } = null!;


    public virtual Member Member { get; set; } = null!;
}
