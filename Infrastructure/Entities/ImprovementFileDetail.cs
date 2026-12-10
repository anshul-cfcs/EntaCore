using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class ImprovementFileDetail
{
    public Guid FileId { get; set; }

    public Guid ImprovementId { get; set; }

    public string OriginalFileName { get; set; } = null!;

    public string FileName { get; set; } = null!;

    public int? FileTypeId { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? DeletedAt { get; set; }

    public Guid? DeletedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }
}
