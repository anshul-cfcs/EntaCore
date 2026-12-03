using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocumentMaster
{
    public Guid DocumentId { get; set; }

    public string DocumentName { get; set; } = null!;

    public int PlantId { get; set; }

    public int DepartmentId { get; set; }

    public int CategoryId { get; set; }

    public int? SubCatId { get; set; }

    public int? SubCatId2 { get; set; }

    public DateOnly? DocumentValidFrom { get; set; }

    public DateOnly? DocumentValidUpto { get; set; }

    public string? Remark { get; set; }

    public int? ApprovalBy { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? ApprovalRemark { get; set; }

    public short? DocumentVersion { get; set; }

    public short? FileCount { get; set; }

    public int? Status { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
