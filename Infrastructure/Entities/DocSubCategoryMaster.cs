using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocSubCategoryMaster
{
    public int SubCatId { get; set; }

    public string SubCatName { get; set; } = null!;

    public int CategoryId { get; set; }

    public string? Remark { get; set; }

    public int? OrderNo { get; set; }

    public bool Active { get; set; }

    public long? AddBy { get; set; }

    public DateTime? AddDate { get; set; }
}
