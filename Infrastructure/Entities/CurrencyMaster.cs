using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class CurrencyMaster
{
    public int CurrencyId { get; set; }

    public string? CurrencyName { get; set; }

    public string? ShortName { get; set; }

    public double? BaseConversionRate { get; set; }

    public string? Description { get; set; }

    public bool? IsActive { get; set; }
}
