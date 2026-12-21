using Application.DTOs;
using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Services.MailTemplate;
using Microsoft.EntityFrameworkCore;
using System.Collections.Specialized;
using System.Text;

namespace Infrastructure.Services
{

    public class AccountMailService : IAccountMailService
    {
        private readonly IMailService _mailService;
        private readonly CoreDbContext _context;
        public AccountMailService(CoreDbContext context, IMailService mailService)
        {
            _context = context;
            _mailService = mailService;
        }
        private string GetHeader()
        {
            return "<html><head><style type=\"text/css\">body{font-size: 11px;font-family: Verdana, sans-serif; line-height: 18px;} td{ font-size:11px }</style></head><body>";
        }
        private string GetFooter(string TenantName, string TenantAddress, string contactNo, string contactEmail)
        {
            var sbFooter = new StringBuilder();

            sbFooter.Append("<br />");
            sbFooter.Append("--------");
            sbFooter.Append("<div style='font-family:Verdana;font-size:10pt'>With best regards <br />");
            sbFooter.Append("<strong>" + TenantName + "</strong></div><br />");
            sbFooter.Append("<div style='font-family:Verdana;font-size:10pt'>");
            sbFooter.Append("<strong>" + TenantAddress + "</strong><br/>");
            sbFooter.Append("Contact No. : " + contactNo + "<br/>");
            sbFooter.Append("Mail : " + contactEmail + "<br/>");
            sbFooter.Append("<br/><hr><div style='text-align:center;'>This is a system generated mail</div>");
            sbFooter.Append("</div></body></html>");

            return sbFooter.ToString();
        }
        private async Task<MailFooterInfo> GetMailFooterInfoAsync(int tenantId)
        {
            var data = await _context.MailConfigurationMasters.AsNoTracking()
                .Where(x => x.IsActive && !x.IsDeleted &&
                    ((tenantId > 0 && x.TenantId == tenantId && x.Tenant != null) || (x.TenantId == null && x.IsDefault)))
                .OrderByDescending(x => x.TenantId.HasValue)
                .Select(x => new MailFooterInfo
                {
                    TenantName = (x.Tenant == null ? x.DisplayTenantName : x.Tenant.TenantName) ?? string.Empty,
                    TenantAddress = (x.Tenant == null ? x.DisplayTenantAddress : x.Tenant.AddressLine1) ?? string.Empty,
                    ContactNo = (x.Tenant == null ? x.ContactNo : (!string.IsNullOrEmpty(x.Tenant.Mobile) ? x.Tenant.Mobile : x.Tenant.Phone)) ?? string.Empty,
                    ContactEmail = x.ContactEmail ?? string.Empty,
                    SiteUrl = x.SiteUrl ?? string.Empty
                }).FirstOrDefaultAsync();

            return data ?? new MailFooterInfo();
        }
        public async Task SendLoginOtpAsync(LoginResultDto result)
        {
            if (result == null || string.IsNullOrWhiteSpace(result.EmailID))
                return;

            var footer = await GetMailFooterInfoAsync(result.TenantID);
            var subject = "Login two factor authentication OTP : " + footer.TenantName;
            var body = GetHeader() + AccountMailTemplates.BuildLoginOtpBody(result.FullName, result.OTP ?? string.Empty) + GetFooter(footer.TenantName, footer.TenantAddress, footer.ContactNo, footer.ContactEmail);

            var mail = new MailConfigModel
            {
                Subject = subject,
                Body = body,
                AddToType = 1,
                MailCollection = new NameValueCollection
            {
                { result.EmailID, result.FullName }
            },
                TenantId = result.TenantID,
            };

            await _mailService.SendMailHtmlAsync(mail);
        }
        public async Task SendForgotPasswordOtpAsync(LoginResultDto result)
        {
            if (string.IsNullOrWhiteSpace(result.EmailID)) return;

            var footer = await GetMailFooterInfoAsync(result.TenantID);

            var resetLink = string.IsNullOrWhiteSpace(footer.SiteUrl) ? string.Empty : $"{footer.SiteUrl}/reset-password?salt={result.OTPKey}";

            var subject = "Password reset request : " + footer.TenantName;
            var body = GetHeader() + AccountMailTemplates.BuildForgotPasswordOtpBody(result.FullName, result.OTP ?? string.Empty, resetLink) + GetFooter(footer.TenantName, footer.TenantAddress, footer.ContactNo, footer.ContactEmail);

            var mail = new MailConfigModel
            {
                Subject = subject,
                Body = body,
                AddToType = 1,
                MailCollection = new NameValueCollection
            {
                { result.EmailID, result.FullName }
            },
                TenantId = result.TenantID
            };

            await _mailService.SendMailHtmlAsync(mail);
        }

        public async Task SendPasswordChangedAsync(LoginResultDto result)
        {
            if (string.IsNullOrWhiteSpace(result.EmailID)) return;
            var mailConfig = await GetMailFooterInfoAsync(result.TenantID);

            var subject = $"EntaCore - Password update notification : {mailConfig.TenantName}";

            var body = GetHeader() + AccountMailTemplates.BuildPasswordChangedBody(result.FullName) + GetFooter(mailConfig.TenantName, mailConfig.TenantAddress, mailConfig.ContactNo, mailConfig.ContactEmail);

            var mail = new MailConfigModel
            {
                Subject = subject,
                Body = body,
                AddToType = 1,
                MailCollection = new NameValueCollection
            {
                {result.EmailID.Trim(), result.FullName }
            },
                TenantId = result.TenantID
            };

            await _mailService.SendMailHtmlAsync(mail);
        }
        private class MailFooterInfo
        {
            public string TenantName { get; set; } = string.Empty;
            public string TenantAddress { get; set; } = string.Empty;
            public string ContactNo { get; set; } = string.Empty;
            public string ContactEmail { get; set; } = string.Empty;
            public string SiteUrl { get; set; } = string.Empty;
        }
    }
}
