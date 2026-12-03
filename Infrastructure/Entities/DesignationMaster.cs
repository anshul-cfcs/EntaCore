using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DesignationMaster
{
    public int DesignationId { get; set; }

    public string DesignationName { get; set; } = null!;

    public bool Active { get; set; }
}
