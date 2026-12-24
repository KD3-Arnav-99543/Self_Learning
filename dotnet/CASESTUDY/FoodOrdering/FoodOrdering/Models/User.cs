using System;
using System.Collections.Generic;

namespace FoodOrdering.Models;

public partial class User
{
    public int Uid { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Password { get; set; }

    public string? Mobile { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
