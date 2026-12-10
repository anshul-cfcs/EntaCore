using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class PlantMaster
{
    public int PlantId { get; set; }

    public string PlantName { get; set; } = null!;

    public int CompanyId { get; set; }

    public int? ZoneId { get; set; }

    public string? PlantAddress { get; set; }

    public Guid? PlantManagerId { get; set; }

    public string? PlantManagerName { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public virtual ZoneMaster? Zone { get; set; }
}
