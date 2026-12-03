using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocumentUpdateLog
{
    public int LogId { get; set; }

    public Guid DocumentId { get; set; }

    public int? VersionNo { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }

    public bool IsActive { get; set; }
}
