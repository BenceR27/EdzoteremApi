using System;
using System.Collections.Generic;

namespace Edzoterem.Models;

public partial class Member
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? City { get; set; }

    public int BirthYear { get; set; }

    public DateTime? RegTime { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}
