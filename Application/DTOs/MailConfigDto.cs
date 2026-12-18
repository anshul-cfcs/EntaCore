namespace Application.DTOs
{
    public class MailConfigDto
    {
    }
    public class MailConfigInsUpdRequest
    {
        public Guid MailConfigurationId { get; set; }
        public int TenantId { get; set; }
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
        public int TenantId { get; set; }
    }
    public class MailConfigListResultDto
    {
        [System.Text.Json.Serialization.JsonPropertyName("canView")]
        public bool BtnView { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("canEdit")]
        public bool BtnEdit { get; set; }
        [System.Text.Json.Serialization.JsonPropertyName("canDelete")]
        public bool BtnDelete { get; set; }
        public Guid MailConfigurationId { get; set; }
        public int TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string SenderMailId { get; set; } = string.Empty;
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
        public int TenantId { get; set; }
        public string TenantName { get; set; } = string.Empty;
        public string SenderMailId { get; set; } = string.Empty;
        public string Smtpserver { get; set; } = string.Empty;
        public int Smtpport { get; set; }
        public bool SslMode { get; set; }
        public string FromMailId { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;
        public string DisplayTenantName { get; set; } = string.Empty;
        public string DisplayTenantAddress { get; set; } = string.Empty;
        public string ContactNo { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public string UpdatedAt { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}
