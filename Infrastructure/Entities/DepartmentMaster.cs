using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DepartmentMaster
{
    public int DepartmentId { get; set; }

    public string? DepartmentName { get; set; }

    public bool? LockedDoc { get; set; }

    public bool? Active { get; set; }
}
