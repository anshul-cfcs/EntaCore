using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocumentFileMaster
{
    public Guid FileId { get; set; }

    public Guid DocumentId { get; set; }

    public int DocumentTypeId { get; set; }

    public string FileName { get; set; } = null!;

    public string OriginalFileName { get; set; } = null!;

    public DateOnly? ValidFrom { get; set; }

    public DateOnly? ValidUpto { get; set; }

    public int? OrderNo { get; set; }

    public decimal? FileSize { get; set; }

    public short? FileVersion { get; set; }

    public long? ApprovalBy { get; set; }

    public DateTime? ApprovalDate { get; set; }

    public string? ApprovalRemark { get; set; }

    public int? Status { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
