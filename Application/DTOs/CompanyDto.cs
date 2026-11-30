using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.DTOs
{
    public class CompanyDto
    {
    }
    public class CompanyDetailDto
    {
        public int CompanyId { get; set; }

        public string CompanyCode { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string? LegalName { get; set; }
        public string? CompanyLogo { get; set; }
        public string? SubTitle { get; set; }

        public string? RegistrationNo { get; set; }
        public string? Gstno { get; set; }

        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? CityName { get; set; }
        public string? Pin { get; set; }
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string TimeZoneName { get; set; } = string.Empty;
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? MailId { get; set; }
        public string? WebsiteUrl { get; set; }
        public string? PrimaryContactName { get; set; }
        public string? PrimaryContactPhone { get; set; }
        public string? PrimaryContactEmail { get; set; }
        public string? TimeZoneId { get; set; }
        public int? BaseUtcOffsetSec { get; set; }
        public byte FinancialYearStartMonth { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyName { get; set; }
        public int? SubscriptionPlanId { get; set; }
        public string? SubscriptionPlanName { get; set; }
        public DateTime? SubscriptionStartDate { get; set; }
        public string? PlanStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public string? PlanEndDate { get; set; }
        public int GracePeriodDays { get; set; }
        public int? MaxBranches { get; set; }
        public int? MaxUsers { get; set; }
        public bool IsTrial { get; set; }
        public DateTime? CompanyValidFrom { get; set; }
        public DateTime? CompanyValidUpto { get; set; }
        public bool IsActive { get; set; }
        public string CompanyStatus { get; set; } = string.Empty;
        public string? StatusName { get; set; }
        public long? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? UpdatedBy { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
    public class CompanyFilters
    {
        [Required(ErrorMessage = "Page Index is Required")]
        public int PageNo { get; set; } = 1;

        [Required(ErrorMessage = "Page Size is Required")]
        public int PageSize { get; set; } = int.MaxValue;

        public string SortColumnName { get; set; } = "";
        public bool SortDirection { get; set; } = false;

        public string SearchString { get; set; } = "";

        // 2 = All, 1 = Active, 0 = Inactive
        public int Active { get; set; } = 2;
    }
    public class CompanyInsUpdtRequest
    {
        public int? CompanyID { get; set; }

        public CompanyInfoDto Company { get; set; } = new();
        public SubscriptionInfoDto? Subscription { get; set; }
    }
    public class CompanyListDto
    {
        public int CompanyId { get; set; }
        public string CompanyCode { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyLogo { get; set; }
        public string? MailId { get; set; }
        public string? Mobile { get; set; }
        public string? CityName { get; set; }
        public int? CurrencyId { get; set; }
        public string? CurrencyName { get; set; }

        public int? SubscriptionPlanId { get; set; }
        public string? SubscriptionPlanName { get; set; }
        public DateTime? SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public int GracePeriodDays { get; set; }

        public int? MaxBranches { get; set; }
        public int? MaxUsers { get; set; }

        public bool IsTrial { get; set; }
        public DateTime? CompanyValidFrom { get; set; }
        public DateTime? CompanyValidUpto { get; set; }
        public string CompanyStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long? UpdatedBy { get; set; }
        public bool IsActive { get; set; }
    }
    public class CompanyInfoDto
    {
        public string CompanyName { get; set; } = string.Empty;
        public string? LegalName { get; set; }
        public string? CompanyLogo { get; set; }
        public string? SubTitle { get; set; }

        public string? CompanyCode { get; set; }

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
        public string CompanyStatus { get; set; } = "ACTIVE";

        public DateTime? CompanyValidFrom { get; set; }
        public DateTime? CompanyValidUpto { get; set; }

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
    public class SubscriptionInfoDto
    {
        public int SubscriptionPlanId { get; set; }
        public DateTime SubscriptionStartDate { get; set; }

    }
}
