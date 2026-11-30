using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class CompanyCodeCounter
{
    public string Prefix { get; set; } = null!;

    public int LastNumber { get; set; }

    public DateTime UpdatedAt { get; set; }
}
