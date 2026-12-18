using System;
using System.Collections.Generic;

namespace Infrastructure.Entities;

public partial class EmployeeMasterTenant
{
    public Guid EmployeeId { get; set; }

    public string? TitleName { get; set; }

    public string FirstName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string? LastName { get; set; }

    public string? FullName { get; set; }

    public int? PlantId { get; set; }

    public int? DepartmentId { get; set; }

    public int? DesignationId { get; set; }

    public int? EmploymentTypeId { get; set; }

    public string? CareOfTypeText { get; set; }

    public string? CareOfPersonName { get; set; }

    public int? TeamId { get; set; }

    public Guid? ManagerId { get; set; }

    public Guid? SubManagerId { get; set; }

    public Guid? SuperManagerId { get; set; }

    public int? GenderId { get; set; }

    public string? EmailId { get; set; }

    public DateOnly? JoiningDate { get; set; }

    public string? ProfilePhoto { get; set; }

    public string? SignatureImage { get; set; }

    public string? Pfno { get; set; }

    public DateTime? Dob { get; set; }

    public string? PanNo { get; set; }

    public string? AadharNo { get; set; }

    public bool IsExited { get; set; }

    public DateOnly? ExitDate { get; set; }

    public string? Comments { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsActive { get; set; }

    public bool IsDeleted { get; set; }

    public int? ZoneId { get; set; }

    public int TenantId { get; set; }

    public int CompanyId { get; set; }

    public Guid? CreatedBy { get; set; }

    public Guid? UpdatedBy { get; set; }

    public int? RoleId { get; set; }

    public string? EmployeeCode { get; set; }

    public virtual ICollection<EmployeeMasterTenant> InverseManager { get; set; } = new List<EmployeeMasterTenant>();

    public virtual ICollection<EmployeeMasterTenant> InverseSuperManager { get; set; } = new List<EmployeeMasterTenant>();

    public virtual EmployeeMasterTenant? Manager { get; set; }

    public virtual EmployeeMasterTenant? SuperManager { get; set; }

    public virtual ZoneMaster? Zone { get; set; }
}
