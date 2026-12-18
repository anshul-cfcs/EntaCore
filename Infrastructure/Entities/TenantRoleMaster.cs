using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class TenantRoleMaster
{
    public int RoleId { get; set; }

    public string RoleCode { get; set; } = null!;

    public string RoleName { get; set; } = null!;

    public string? Description { get; set; }

    public bool IsActive { get; set; }
}
