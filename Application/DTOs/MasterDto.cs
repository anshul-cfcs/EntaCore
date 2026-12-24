using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Application.DTOs
{
    public class MasterListRequest
    {
        public string? SearchString { get; set; }
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortColumnName { get; set; }
        public bool SortDirection { get; set; }
    }

    //===================================
    public class UserListRequest : MasterListRequest
    {
        public int CompanyID { get; set; }
        public int PlantID { get; set; }
        public int RoleID { get; set; }
        public int DepartmentID { get; set; }
        public Guid ManagerID { get; set; }
        public Guid SuperManagerID { get; set; }

        [Range(0, 2)]
        public int Active { get; set; } = 2;
    }

    public class UserList
    {
        public Guid EmployeeID { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmailID { get; set; }
        public string? Mobile { get; set; }
        public int? RoleID { get; set; }
        public string? RoleName { get; set; }
        public string? FullName { get; set; }
        public string? ProfilePhoto { get; set; }
        public string? ProfilePhotoPath { get; set; }
        public string? ManagerName { get; set; }
        public string? GenderName { get; set; }
        public bool? IsActive { get; set; }
        public string? StatusName { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime CreatedAtText { get; set; }
        public string? UpdatedByName { get; set; }
        public DateTime? UpdatedAtText { get; set; }
    }
    public class UserInsUpdt : IValidatableObject
    {
        public Guid EmployeeID { get; set; }

        [Range(0, long.MaxValue)]
        public long UserLoginID { get; set; }
        [StringLength(50)]
        public string? EmployeeCode { get; set; }

        [Range(1, int.MaxValue)]
        public int RoleID { get; set; }

        [Required, StringLength(200)]
        public string UserName { get; set; } = string.Empty;

        public bool IsTwoFactorAuth { get; set; }
        public bool IsDMS { get; set; }
        public bool IsCase { get; set; }
        public bool IsCompliance { get; set; }
        public bool IsTrading { get; set; }
        public bool IsBulkMail { get; set; }
        public bool IsAllowSMS { get; set; }
        public bool IsAllowEmail { get; set; }
        public bool LoginActive { get; set; } = true;

        
        [StringLength(50)]
        public string? TitleName { get; set; }

        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [Range(0, int.MaxValue)]
        public int CompanyID { get; set; }
        public int? ZoneID { get; set; }
        public int? PlantID { get; set; }
        public int? DepartmentID { get; set; }
        public int? DesignationID { get; set; }
        public int? EmpTypeId { get; set; }

        [StringLength(50)]
        public string? CareOfTypeText { get; set; }

        [StringLength(300)]
        public string? CareOfPersonName { get; set; }

        public int? TeamID { get; set; }
        public Guid? ManagerID { get; set; }
        public Guid? SubManagerID { get; set; }
        public Guid? SuperManagerID { get; set; }
        public int? GenderId { get; set; }

        [StringLength(200)]
        public string? EmailID { get; set; }

        [StringLength(50)]
        public string? Mobile { get; set; }
        public DateOnly? JoiningDate { get; set; }
        public string? ProfilePhoto { get; set; }
        public string? SignatureImage { get; set; }

        [StringLength(200)]
        public string? PFNO { get; set; }

        public DateOnly? Dob { get; set; }

        [StringLength(50)]
        public string? PanNo { get; set; }

        [StringLength(100)]
        public string? AadharNo { get; set; }

        [StringLength(50)]
        public string? Comments { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (RoleID < 2) yield break;

            if (string.IsNullOrWhiteSpace(EmailID))
                yield return new ValidationResult("Email is required.", [nameof(EmailID)]);
            if (string.IsNullOrWhiteSpace(Mobile))
                yield return new ValidationResult("Mobile is required.", [nameof(Mobile)]);

            if (RoleID == 2) yield break;

            if (JoiningDate is null || JoiningDate == DateOnly.MinValue)
                yield return new ValidationResult("Joining date is required.", [nameof(JoiningDate)]);
            if (string.IsNullOrWhiteSpace(TitleName))
                yield return new ValidationResult("Title is required.", [nameof(TitleName)]);
            if (GenderId is not > 0)
                yield return new ValidationResult("Gender is required.", [nameof(GenderId)]);
            if (CompanyID <= 0)
                yield return new ValidationResult("Company is required.", [nameof(CompanyID)]);
            if (PlantID is not > 0)
                yield return new ValidationResult("Plant is required.", [nameof(PlantID)]);
            if (DepartmentID is not > 0)
                yield return new ValidationResult("Department is required.", [nameof(DepartmentID)]);
            if (EmpTypeId is not > 0)
                yield return new ValidationResult("Employee type is required.", [nameof(EmpTypeId)]);
            if (ManagerID is null || ManagerID == Guid.Empty)
                yield return new ValidationResult("Manager is required.", [nameof(ManagerID)]);
        }
    }
    public class UserDetail : UserList
    {
        public long  UserLoginID { get; set; }
        public string? UserName { get; set; }
        public bool? IsTwoFactorAuth { get; set; }
        public bool? IsDMS { get; set; }
        public bool? IsCase { get; set; }
        public bool? IsCompliance { get; set; }
        public bool? IsTrading { get; set; }
        public bool? IsBulkMail { get; set; }
        public bool? IsAllowEmail { get; set; }
        public bool? IsAllowSMS { get; set; }
        public bool? LoginActive { get; set; }

        
        public string? TitleName { get; set; }
        public string? FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string? LastName { get; set; }
        public int? CompanyID { get; set; }
        public string? CompanyName { get; set; }
        public int? PlantID { get; set; }
        public string? PlantName { get; set; }
        public int? ZoneID { get; set; }
        public string? ZoneName { get; set; }
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public int? DesignationID { get; set; }
        public string? DesignationName { get; set; }
        public string? CareOfTypeText { get; set; }
        public string? CareOfPersonName { get; set; }
        public int? TeamID { get; set; }
        public int? EmpTypeID { get; set; }
        public string? EmpTypeName { get; set; }
        public Guid? ManagerID { get; set; }
        public Guid? SuperManagerID { get; set; }
        public string? SuperManagerName { get; set; }
        public Guid? SubManagerID { get; set; }
        public string? SubManagerName { get; set; }
        public int? GenderID { get; set; }
        public DateOnly? JoiningDate { get; set; }
        public string? SignatureImage { get; set; }
        public string? SignatureImagePath { get; set; }
        public string? PFNO { get; set; }
        public DateOnly? Dob { get; set; }
        public string? PanNo { get; set; }
        public string? AadharNo { get; set; }
        public bool? IsExited { get; set; }
        public string? ExitedText { get; set; }
        public DateOnly? ExitDate { get; set; }
        public string? Comments { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
    public class UserInsUpdtResult
    {
        public Guid EmployeeID { get; set; }
        public long UserLoginID { get; set; }
        public bool? IsSuccess { get; set; }
        public string? Message { get; set; }
    }
    //===================================
    public class CompanyList
    {
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyLogo { get; set; } = string.Empty;
        public string CompanyLogoPath { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string CityName { get; set; } = string.Empty;
        public string StateName { get; set; } = string.Empty;
        public string CountryName { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string MailID { get; set; } = string.Empty;
        public string ActiveText { get; set; } = string.Empty;
        public string CreatedAtText { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public string UpdatedAtText { get; set; } = string.Empty;
        public string UpdatedByName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
    public class CompanyInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int CompanyID { get; set; }

        [Required, StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(2_796_204)]
        public string? CompanyLogo { get; set; }

        [StringLength(150)]
        public string? SubTitle { get; set; }

        [StringLength(50)]
        public string? GSTNo { get; set; }

        [StringLength(200)]
        public string? AddressLine1 { get; set; }

        [StringLength(200)]
        public string? AddressLine2 { get; set; }

        [StringLength(100)]
        public string? CityName { get; set; }

        [StringLength(10)]
        public string? PIN { get; set; }

        [Range(1, int.MaxValue)]
        public int? StateID { get; set; }

        [Range(1, int.MaxValue)]
        public int? CountryID { get; set; }

        [StringLength(20)]
        public string? Mobile { get; set; }

        [StringLength(200)]
        public string? MailID { get; set; }

        [Range(1, 12)]
        public byte FinancialYearStartMonth { get; set; } = 4;
        public bool IsActive { get; set; } = true;
    }
    public class CompanyDetail : CompanyList
    {
        public string? SubTitle { get; set; }
        public string? GSTNo { get; set; }
        public string? PIN { get; set; }
        public int? StateID { get; set; }
        public int? CountryID { get; set; }
        public byte FinancialYearStartMonth { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    //===================================
    public class PlantListRequest : MasterListRequest
    {
        [Range(0, int.MaxValue)]
        public int? CompanyID { get; set; }
    }
    public class PlantListResult
    {
        public int PlantID { get; set; }
        public string PlantName { get; set; } = string.Empty;
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public Guid PlantManagerID { get; set; }
        public string PlantManagerName { get; set; } = string.Empty;
        public string PlantAddress { get; set; } = string.Empty;
        public string ZoneName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string ActiveText { get; set; } = string.Empty;
        public string CreatedAtText { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public string UpdatedAtText { get; set; } = string.Empty;
        public string UpdatedByName { get; set; } = string.Empty;
        
    }
    public class PlantInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int PlantID { get; set; }

        [Required, StringLength(200)]
        public string PlantName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CompanyID { get; set; }

        [Range(1, int.MaxValue)]
        public int? ZoneID { get; set; }

        [StringLength(2000)]
        public string? PlantAddress { get; set; }
        public Guid? PlantManagerID { get; set; }

        [StringLength(200)]
        public string? PlantManagerName { get; set; }
    }

    //===================================
    public class DepartmentList
    {
        public int DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public string? ActiveText { get; set; }
        public string? LockStatus { get; set; }
        public bool? LockedDoc { get; set; }
    }
    public class DepartmentInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int DepartmentID { get; set; }

        [Required, StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;
        public bool? LockedDoc { get; set; }
    }

    //===================================
    public class DesignationList
    {
        public int DesignationID { get; set; }
        public string DesignationName { get; set; } = string.Empty;
        public bool Active { get; set; }
    }
    public class DesignationInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int DesignationID { get; set; }

        [Required, StringLength(50)]
        public string DesignationName { get; set; } = string.Empty;
    }

    //===================================
    public class DocumentTypeList
    {
        public int DocTypeID { get; set; }
        public string DocTypeName { get; set; } = string.Empty;
        public string IsDefaultText { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
    }
    public class DocumentTypeInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int DocTypeID { get; set; }

        [Required, StringLength(100)]
        public string DocTypeName { get; set; } = string.Empty;
        public bool? IsDefault { get; set; }
    }

    //===================================
    public class DocumentCategoryList
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ActiveText { get; set; } = string.Empty;
        public bool Active { get; set; }
        public int OrderNo { get; set; }
        public string? Remark { get; set; }
    }
    public class DocumentCategoryInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int CategoryID { get; set; }

        [Required, StringLength(500)]
        public string CategoryName { get; set; } = string.Empty;

        [StringLength(6000)]
        public string? Remark { get; set; }
        public int OrderNo { get; set; }
    }

    //===================================
    public class DocumentSubCategoryListRequest : MasterListRequest
    {
        [Range(0, int.MaxValue)]
        public int? CategoryID { get; set; }
    }
    public class DocumentSubCategoryListResult
    {
        public int SubCatID { get; set; }
        public string SubCatName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public bool Active { get; set; }
        public string ActiveText { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
        public string? Remark { get; set; }
    }
    public class DocumentSubCategoryInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int SubCatID { get; set; }

        [Required, StringLength(150)]
        public string SubCatName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int CategoryID { get; set; }

        [StringLength(6000)]
        public string? Remark { get; set; }
        public int? OrderNo { get; set; }
    }

    //===================================
    public class DocumentSubCategoryLevel2ListRequest : MasterListRequest
    {
        [Range(0, int.MaxValue)]
        public int? SubCatID { get; set; }

        [Range(0, int.MaxValue)]
        public int? CategoryID { get; set; }
    }
    public class DocumentSubCategoryLevel2ListResult
    {
        public int SubCatID2 { get; set; }
        public string SubCatName2 { get; set; } = string.Empty;
        public int SubCatID { get; set; }
        public string SubCatName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string ActiveText { get; set; } = string.Empty;
        public bool Active { get; set; }
        public int? OrderNo { get; set; }
        public string? Remark { get; set; }
    }
    public class DocumentSubCategoryLevel2InsUpdt
    {
        [Range(0, int.MaxValue)]
        public int SubCatID2 { get; set; }

        [Required, StringLength(200)]
        public string SubCatName2 { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int SubCatID { get; set; }

        [StringLength(6000)]
        public string? Remark { get; set; }
        public int? OrderNo { get; set; }
    }

    //===================================
    public class PriorityList
    {
        public int PriorityID { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
        public string? PriorityHTML { get; set; }
    }
    public class PriorityInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int PriorityID { get; set; }

        [Required, StringLength(100)]
        public string PriorityName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? PriorityHTML { get; set; }
        public int? OrderNo { get; set; }
    }
}
