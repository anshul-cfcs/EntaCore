using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class ImprovementMaster
{
    public Guid ImprovementId { get; set; }

    public int? CompanyId { get; set; }

    public int? PlantId { get; set; }

    public int? DepartmentId { get; set; }

    public string? ImprovementTitle { get; set; }

    public string? Description { get; set; }

    public bool? IsLock { get; set; }

    public int? LockBy { get; set; }

    public DateTime? LockDate { get; set; }

    public bool? IsActive { get; set; }

    public int? Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid UpdatedBy { get; set; }
}
