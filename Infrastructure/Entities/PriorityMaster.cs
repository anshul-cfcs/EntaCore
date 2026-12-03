using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class PriorityMaster
{
    public int PriorityId { get; set; }

    public string PriorityName { get; set; } = null!;

    public string? PriorityHtml { get; set; }

    public int? OrderNo { get; set; }
}
