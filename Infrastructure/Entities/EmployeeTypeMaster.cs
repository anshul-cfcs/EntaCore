using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class EmployeeTypeMaster
{
    public int TypeId { get; set; }

    public string TypeName { get; set; } = null!;
}
