using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Helpers
{
    public static class StoredProcudures
    {
        public static class SuperAdmin
        {
            public const string GetTenantList = "dbo.TenantList";
            public const string GetTenantDetail = "dbo.TenantDetail";
            public const string TenantInsUpdt = "dbo.TenantInsUpdt";

            public const string AdminList = "dbo.AdminList";
            public const string AdminInsUpdt = "dbo.AdminInsUpdt";
            public const string AdminDetail = "dbo.AdminDetail";

            public const string MailConfigList = "dbo.MailConfigList";
            public const string MailConfigDetail = "dbo.MailConfigDetail";
            public const string MailConfigInsUpdt = "dbo.MailConfigInsUpdt";
        }
        public static class Account
        {
            public const string UserLoginCheck = "dbo.UserLoginCheck";
            public const string UserLoginOTPCheck = "dbo.UserLoginOTPCheck";
            public const string UserForgotPassword = "dbo.UserForgotPassword";
            public const string UserResetPassword = "dbo.UserResetPassword";
            public const string UserPasswordUpdate = "dbo.UserPasswordUpdate";
            public const string LoginOTPRegenerate = "dbo.LoginOTPRegenerate";
            public const string GenerateSetPasswordLink = "dbo.GenerateSetPasswordLink";
        }
        public static class Document
        {
            public const string DocumentList = "dbo.DocumentList";
            public const string DocumentDetail = "dbo.DocumentDetail";
            public const string DocumentInsUpdt = "dbo.DocumentInsUpdt";
        }
    }
}
