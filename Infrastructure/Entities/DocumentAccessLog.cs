using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocumentAccessLog
{
    public Guid AccessLogId { get; set; }

    public Guid FileId { get; set; }

    public Guid DocumentId { get; set; }

    public int? DocTypeId { get; set; }

    public string? DocTypeName { get; set; }

    public string? OriginalFileName { get; set; }

    public string? Ip { get; set; }

    public DateTime? AccessAt { get; set; }

    public Guid? AccessBy { get; set; }

    public bool IsActive { get; set; }
}
