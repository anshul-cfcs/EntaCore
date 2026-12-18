using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Application.DTOs
{
    public class AdminDto
    {
    }
    public class AdminListFilterDto
    {
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortColumnName { get; set; } = "";
        public bool SortDirection { get; set; } = false;
        public string SearchString { get; set; } = "";
        public int Active { get; set; } = 2;
        public int TenantId { get; set; }
    }
    public class AdminListDto
    {
        [JsonPropertyName("canView")]
        public bool BtnView { get; set; }
        [JsonPropertyName("canEdit")]
        public bool BtnEdit { get; set; }
        [JsonPropertyName("canDelete")]
        public bool BtnDelete { get; set; }
        public Guid EmployeeId { get; set; }
        public long UserLoginId { get; set; }
        public string? EmployeeCode { get; set; }
        public string? RoleName { get; set; }
        public int TenantId { get; set; }
        public string? TenantName { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? ProfilePhoto { get; set; }
        public string? GenderName { get; set; }
        public string? StatusName { get; set; }
        public string EmailId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool LoginActive { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
    public class AdminInsUpdtResultDto
    {
        public Guid EmployeeId { get; set; }
        public long UserLoginId { get; set; }
    }
    public class AdminInsUpdtRequestDto
    {
        public int TenantId { get; set; }
        public int UserID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public string EmailId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool SendSetPasswordLinkOnEmail { get; set; } = true;
    }
    public class AdminDetailDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string? LastName { get; set; }

        public string? MobileNo { get; set; }
        public string EmailId { get; set; } = string.Empty;
        public string? PhoneNo { get; set; }

        public string? Designation { get; set; } = "Tenant Admin";

        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsTwoFactorAuth { get; set; }
        public bool IsAllowSms { get; set; }
        public bool IsAllowEmail { get; set; }
        public bool SendPasswordToEmail { get; set; }
    }
}
