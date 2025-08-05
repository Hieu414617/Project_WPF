using System;
using System.Collections.Generic;

namespace Project_3.Models;

public partial class TestQuestion
{
    public int TestId { get; set; }

    public int QuestionId { get; set; }

    public int OrderIndex { get; set; }

    public virtual Question Question { get; set; } = null!;

    public virtual Test Test { get; set; } = null!;
}
