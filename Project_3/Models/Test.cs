using System;
using System.Collections.Generic;

namespace Project_3.Models;

public partial class Test
{
    public int TestId { get; set; }

    public string Title { get; set; } = null!;

    public int? CreatedBy { get; set; }

    public int? CategoryId { get; set; }

    public int Time { get; set; }

    public virtual Category? Category { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<TestQuestion> TestQuestions { get; set; } = new List<TestQuestion>();

    public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
}
