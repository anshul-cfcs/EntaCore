using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class StatusMaster
{
    public int StatusId { get; set; }

    public string? StatusName { get; set; }

    public string? StatusHtml { get; set; }

    public bool IsDms { get; set; }

    public bool IsCase { get; set; }

    public bool IsCompliance { get; set; }

    public bool IsTrade { get; set; }

    public bool IsBulkMail { get; set; }

    public bool IsActive { get; set; }
}
