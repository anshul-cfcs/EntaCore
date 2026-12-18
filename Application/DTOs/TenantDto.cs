using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.DTOs
{
    public class TenantDto
    {
    }
    public class TenantDetailDto
    {
        public int TenantId { get; set; }

        public string TenantCode { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string? LegalName { get; set; }
        public string? TenantLogo { get; set; }
        public string? SubTitle { get; set; }

        public string? RegistrationNo { get; set; }
        public string? Gstno { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? CityName { get; set; }
        public string? Pin { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
        public string? TimeZoneName { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? MailId { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? PrimaryContactName { get; set; }
        public string? PrimaryContactPhone { get; set; }
        public string? PrimaryContactEmail { get; set; }
        public int? TimeZoneId { get; set; }
        public int? BaseUtcOffsetSec { get; set; }
        public byte FinancialYearStartMonth { get; set; }
        public int? CurrencyId { get; set; }
        public int GracePeriodDays { get; set; }
        public int? MaxBranches { get; set; }
        public int? MaxUsers { get; set; }
        public bool IsTrial { get; set; }
        public DateTime? TenantValidFrom { get; set; }
        public DateTime? TenantValidUpto { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsDMS { get; set; }
        public bool IsCase { get; set; }
        public bool IsCompliance { get; set; }
        public bool IsTrading { get; set; }
        public bool IsBulkMail { get; set; }
        public string TenantStatus { get; set; } = string.Empty;
        public string? StatusName { get; set; }
        public long? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
    public class TenantFilters
    {
        [Required(ErrorMessage = "Page Index is Required")]
        public int PageNo { get; set; } = 1;

        [Required(ErrorMessage = "Page Size is Required")]
        public int PageSize { get; set; } = 10;

        public string SortColumnName { get; set; } = "";
        public bool SortDirection { get; set; } = false;

        public string SearchString { get; set; } = "";

        // 2 = All, 1 = Active, 0 = Inactive
        public int Active { get; set; } = 2;
    }
    public class TenantInsUpdtRequest
    {
        public int? TenantID { get; set; }

        public TenantInfoDto Tenant { get; set; } = new();
    }
    public class TenantListDto
    {
        [JsonPropertyName("canView")]
        public bool BtnView { get; set; }
        [JsonPropertyName("canEdit")]
        public bool BtnEdit { get; set; }
        [JsonPropertyName("canDelete")]
        public bool BtnDelete { get; set; }
        public int TenantId { get; set; }
        public string TenantCode { get; set; } = string.Empty;
        public string TenantName { get; set; } = string.Empty;
        public string? TenantLogo { get; set; }
        public string? MailId { get; set; }
        public string? Mobile { get; set; }
        public string? CityName { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyName { get; set; }

        public int GracePeriodDays { get; set; }

        public int? MaxBranches { get; set; }
        public int? MaxUsers { get; set; }

        public bool IsTrial { get; set; }
        public DateTime? TenantValidFrom { get; set; }
        public DateTime? TenantValidUpto { get; set; }
        public string TenantStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public long? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public bool IsActive { get; set; }
    }
    public class TenantInfoDto
    {
        public string TenantName { get; set; } = string.Empty;
        public string? LegalName { get; set; }
        public string? TenantLogo { get; set; }
        public string? SubTitle { get; set; }

        public string? TenantCode { get; set; }

        public string? RegistrationNo { get; set; }
        public string? Gstno { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? CityName { get; set; }
        public string? Pin { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }

        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? MailId { get; set; }

        public string? WebsiteUrl { get; set; }
        public string? PrimaryContactName { get; set; }
        public string? PrimaryContactPhone { get; set; }
        public string? PrimaryContactEmail { get; set; }

        public int? TimeZoneId { get; set; }
        public int? BaseUtcOffsetSec { get; set; }
        public byte FinancialYearStartMonth { get; set; }
        public int? CurrencyId { get; set; }

        public bool IsTrial { get; set; }
        public string TenantStatus { get; set; } = "ACTIVE";

        public DateTime? TenantValidFrom { get; set; }
        public DateTime? TenantValidUpto { get; set; }

        public int GracePeriodDays { get; set; }
        public int? MaxBranches { get; set; }
        public int? MaxUsers { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsDMS { get; set; } = true;
        public bool IsCase { get; set; } = true;
        public bool IsCompliance { get; set; } = true;
        public bool IsTrading { get; set; } = true;
        public bool IsBulkMail { get; set; } = true;
    }
}
