using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class WorkStatusMaster
{
    public int WorkStatusId { get; set; }

    public string WorkStatusName { get; set; } = null!;

    public string? WorkStatusHtml { get; set; }

    public int OrderNo { get; set; }
}
