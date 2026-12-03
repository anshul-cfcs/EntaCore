using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class AccountDto
    {
    }
    public class ChangePasswordRequest
    {
        public string PasswordHash { get; set; } = string.Empty;
    }
    public class ForgotPasswordRequest
    {
        public string UserName { get; set; } = string.Empty;
    }
    public class LoginTenantAccessDto
    {
        public int TenantId { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsSystemTenant { get; set; }
        public DateTime? TenantValidFrom { get; set; }
        public DateTime? TenantValidUpto { get; set; }
        public DateTime? SubscriptionStartDate { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public int GracePeriodDays { get; set; }
    }
    public class LoginOTPRegenerateRequest
    {
        public Guid OTPKey { get; set; }
    }
    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string UserSalt { get; set; } = string.Empty;
        public string? ClientName { get; set; }
        public string? ClientVersion { get; set; }
        public string? Platform { get; set; }
        public string? ClientIP { get; set; }
    }
    public class LoginResultDto
    {
        public long UserLoginID { get; set; }
        public Guid EmployeeID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string EmailID { get; set; } = string.Empty;
        public int TenantID { get; set; }
        public string RoleCode { get; set; } = string.Empty;
        public int RoleID { get; set; }
        public string AuthCode { get; set; } = string.Empty;
        public bool IsTwoFactorAuth { get; set; }
        public string? OTP { get; set; }
        public Guid? OTPKey { get; set; }

        public int PasswordAge { get; set; }
        public int PasswordChangeReminderDays { get; set; }
    }
    public class LoginTokenDetail
    {
        public long UserLoginID { get; set; }
        public Guid EmployeeID { get; set; }
        public int TenantID { get; set; }
        public int? BranchID { get; set; }
        public int? ZoneID { get; set; }
        public int RoleID { get; set; }
        public string RoleCode { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string AuthCode { get; set; } = string.Empty;
    }
    public class ResetPasswordRequest
    {
        public Guid ResetSalt { get; set; }
        public string OTP { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
    public class TokenDetailDto
    {
        public string Token { get; set; } = string.Empty;
        public string ExpiryTime { get; set; } = string.Empty;
        public long UserLoginID { get; set; }
        public Guid EmployeeID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string LoginName { get; set; } = string.Empty;
        public int TenantID { get; set; }
        public int RoleID { get; set; }
        public int? BranchID { get; set; }
        public int? ZoneID { get; set; }
        public int PasswordAge { get; set; }
        public int PasswordChangeReminderDays { get; set; }
        public bool SubscriptionExpired { get; set; }
        public bool RedirectToRenewal { get; set; }
        public bool IsTwoFactorAuth { get; set; }
        public bool IsDMS { get; set; }
        public bool IsCompliance { get; set; }
        public bool IsCase { get; set; }
        public bool IsTrade { get; set; }
        public bool IsBulkMail { get; set; }
    }
    public class TwoFactorOTPRequest
    {
        public Guid OTPKey { get; set; }
        public string OTP { get; set; } = string.Empty;
        public string UserSalt { get; set; } = string.Empty;
        public string? ClientName { get; set; }
        public string? ClientVersion { get; set; }
        public string? Platform { get; set; }
        public string? ClientIP { get; set; }
    }
    public class VerifyLoginOTPRequest
    {
        public Guid OTPKey { get; set; }
        public string OTP { get; set; } = string.Empty;
        public string UserSalt { get; set; } = string.Empty;
        public string? ClientName { get; set; }
        public string? ClientVersion { get; set; }
        public string? Platform { get; set; }
        public string? ClientIP { get; set; }
    }
    public class VerifyLoginOTPResultDto
    {
        public long UserLoginID { get; set; }
        public Guid EmployeeID { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string EmailID { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public int TenantID { get; set; }
        public int? BranchID { get; set; }

        public int RoleID { get; set; }
        public string RoleCode { get; set; } = string.Empty;
        public string? AuthCode { get; set; }

        public int PasswordAge { get; set; }
        public int PasswordChangeReminderDays { get; set; }
    }
}
