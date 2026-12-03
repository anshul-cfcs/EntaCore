using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class WorkUpdateLog
{
    public long WorkUpdateId { get; set; }

    public Guid WorkId { get; set; }

    public int? UpdateBy { get; set; }

    public DateOnly UpdateDate { get; set; }

    public string? UpdateRemark { get; set; }

    public int? MinuteSpend { get; set; }

    public string? AdminUpdateRemark { get; set; }

    public DateTime? AdminUpdateDate { get; set; }
}
