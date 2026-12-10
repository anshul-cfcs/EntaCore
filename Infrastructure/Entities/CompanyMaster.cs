using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class CompanyMaster
{
    public int CompanyId { get; set; }

    public int TenantId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string? CompanyLogo { get; set; }

    public string? SubTitle { get; set; }

    public string? Gstno { get; set; }

    public string? AddressLine1 { get; set; }

    public string? AddressLine2 { get; set; }

    public string? CityName { get; set; }

    public string? Pin { get; set; }

    public int? StateId { get; set; }

    public int? CountryId { get; set; }

    public string? Mobile { get; set; }

    public string? MailId { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public byte FinancialYearStartMonth { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }
}
