using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class WorkAssignmentMaster
{
    public Guid WorkId { get; set; }

    public string WorkTitle { get; set; } = null!;

    public Guid WorkInchargeId { get; set; }

    public Guid WorkInchargeName { get; set; }

    public DateOnly WorkDeadline { get; set; }

    public byte? PriorityId { get; set; }

    public byte WorkStatusId { get; set; }

    public Guid AssignTo { get; set; }

    public Guid AssignBy { get; set; }

    public string? WorkDescription { get; set; }

    public string? UserRemark { get; set; }

    public string? AdminRemark { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
