using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class DocumentTypeMaster
{
    public int DocTypeId { get; set; }

    public string DocTypeName { get; set; } = null!;

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; }
}
