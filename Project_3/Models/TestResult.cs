using System;
using System.Collections.Generic;

namespace Project_3.Models;

public partial class TestResult
{
    public int ResultId { get; set; }

    public int? UserId { get; set; }

    public int? TestId { get; set; }

    public decimal Score { get; set; }

    public DateTime TestDate { get; set; }

    public virtual Test? Test { get; set; }

    public virtual ICollection<TestDetail> TestDetails { get; set; } = new List<TestDetail>();

    public virtual User? User { get; set; }
}
