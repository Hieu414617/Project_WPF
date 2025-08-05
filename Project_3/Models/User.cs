using System;
using System.Collections.Generic;

namespace Project_3.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public bool Gender { get; set; }

    public string? Address { get; set; }

    public string Role { get; set; } = null!;

    public string? Email { get; set; }

    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

    public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
}
