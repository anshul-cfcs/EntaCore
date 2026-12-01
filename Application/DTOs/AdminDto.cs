using System;
using System.Collections.Generic;
using System.Text;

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
        public int CompanyId { get; set; }
    }
    public class AdminListDto
    {
        public Guid EmployeeId { get; set; }
        public long UserLoginId { get; set; }
        public int CompanyId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string EmailId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool LoginActive { get; set; }
    }
    public class AdminInsUpdtResultDto
    {
        public Guid EmployeeId { get; set; }
        public long UserLoginId { get; set; }
    }
    public class AdminInsUpdtRequestDto
    {
        public Guid EmployeeId { get; set; }
        public int CompanyId { get; set; }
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

        public string? Designation { get; set; } = "Company Admin";

        public string UserName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public bool IsTwoFactorAuth { get; set; }
        public bool IsAllowSms { get; set; }
        public bool IsAllowEmail { get; set; }
        public bool SendPasswordToEmail { get; set; }
    }
}
