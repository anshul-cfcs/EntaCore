using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocSubCategoryMasterLevel2
{
    public int SubCatId2 { get; set; }

    public int SubCatId { get; set; }

    public string SubCatName2 { get; set; } = null!;

    public string? Remark { get; set; }

    public int? OrderNo { get; set; }

    public bool Active { get; set; }

    public DateTime? AddDate { get; set; }

    public Guid? AddBy { get; set; }
}
