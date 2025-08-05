using System;
using System.Collections.Generic;

namespace Project_3.Models;

public partial class TestDetail
{
    public int DetailId { get; set; }

    public int? ResultId { get; set; }

    public int? QuestionId { get; set; }

    public string UserAnswer { get; set; } = null!;

    public bool IsCorrect { get; set; }

    public virtual Question? Question { get; set; }

    public virtual TestResult? Result { get; set; }
}
