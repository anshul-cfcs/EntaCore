namespace Application.DTOs
{
    public class MailConfigDto
    {
    }
    public class MailConfigInsUpdRequest
    {
        public Guid MailConfigurationId { get; set; }
        public int CompanyId { get; set; }
        public bool WantDefaultConfiguration { get; set; }
        public string SenderMailId { get; set; } = string.Empty;
        public string SenderPasswordHash { get; set; } = string.Empty;
        public string Smtpserver { get; set; } = string.Empty;
        public int Smtpport { get; set; }
        public bool SslMode { get; set; } = false;
        public string FromMailId { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
    public class MailConfigInsUpdResultDto
    {
        public Guid MailConfigurationId { get; set; }
    }
    public class MailConfigListRequest
    {
        public int CompanyId { get; set; }
    }
    public class MailConfigListResultDto
    {
        public Guid MailConfigurationId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string SenderMailId { get; set; } = string.Empty;
        public string SenderPasswordHash { get; set; } = string.Empty;
        public string Smtpserver { get; set; } = string.Empty;
        public int Smtpport { get; set; }
        public bool SslMode { get; set; }
        public string FromMailId { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
    public class MailConfigDetailDto
    {
        public Guid MailConfigurationId { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string SenderMailId { get; set; } = string.Empty;
        public string SenderPasswordHash { get; set; } = string.Empty;
        public string Smtpserver { get; set; } = string.Empty;
        public int Smtpport { get; set; }
        public bool SslMode { get; set; }
        public string FromMailId { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public string DisplayCompanyName { get; set; } = string.Empty;
        public string DisplayCompanyAddress { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
