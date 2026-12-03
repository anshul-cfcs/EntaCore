using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class MailConfigurationMasterTenant
{
    public Guid MailConfigurationId { get; set; }

    public string SenderMailId { get; set; } = null!;

    public string SenderPasswordHash { get; set; } = null!;

    public string Smtpserver { get; set; } = null!;

    public int Smtpport { get; set; }

    public bool SslMode { get; set; }

    public string ServiceName { get; set; } = null!;

    public string FromMailId { get; set; } = null!;

    public string FromName { get; set; } = null!;

    public string? DisplayTenantName { get; set; }

    public string? DisplayTenantAddress { get; set; }

    public string? ContactNo { get; set; }

    public string? ContactEmail { get; set; }

    public bool IsDms { get; set; }

    public bool IsCase { get; set; }

    public bool IsCompliance { get; set; }

    public bool IsTrading { get; set; }

    public bool IsBulkMail { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public Guid? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public Guid? UpdatedBy { get; set; }
}
