using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocCategoryMaster
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Remark { get; set; }

    public int OrderNo { get; set; }

    public bool Active { get; set; }

    public int? AddBy { get; set; }

    public DateTime? AddDate { get; set; }
}
