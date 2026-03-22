using System;
using System.Collections.Generic;

namespace ReverseEngineerDemo;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public Guid Password { get; set; }

    public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
}
