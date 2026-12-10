using System.ComponentModel.DataAnnotations;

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
    public class UserList
    {
        
    }
    public class UserInsUpdt
    {
        
    }
    public class UserDetail : UserList
    {
        
    }
    //===================================
    public class CompanyList
    {
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
    public class CompanyInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int CompanyID { get; set; }

        [Required, StringLength(150)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(500)]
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
        public string? CompanyLogo { get; set; }
        public string? SubTitle { get; set; }
        public string? GSTNo { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? CityName { get; set; }
        public string? PIN { get; set; }
        public int? StateID { get; set; }
        public int? CountryID { get; set; }
        public string? Mobile { get; set; }
        public string? MailID { get; set; }
        public byte FinancialYearStartMonth { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long? UpdatedBy { get; set; }
    }

    //===================================
    public class PlantListRequest : MasterListRequest
    {
        [Range(1, int.MaxValue)]
        public int? CompanyID { get; set; }
    }
    public class PlantListResult
    {
        public int PlantID { get; set; }
        public string PlantName { get; set; } = string.Empty;
        public int CompanyID { get; set; }
        public bool IsActive { get; set; }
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
        public bool IsActive { get; set; } = true;
    }
    public class PlantDetail : PlantListResult
    {
        public int? ZoneID { get; set; }
        public string? PlantAddress { get; set; }
        public Guid? PlantManagerID { get; set; }
        public string? PlantManagerName { get; set; }
        public DateTime CreatedAt { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public long? UpdatedBy { get; set; }
    }

    //===================================
    public class DepartmentList
    {
        public int DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public bool? Active { get; set; }
    }
    public class DepartmentInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int DepartmentID { get; set; }

        [Required, StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;
        public bool? LockedDoc { get; set; }
        public bool? Active { get; set; } = true;
    }
    public class DepartmentDetail : DepartmentList
    {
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
        public bool Active { get; set; } = true;
    }
    public class DesignationDetail : DesignationList
    {
    }

    //===================================
    public class DocumentTypeList
    {
        public int DocTypeID { get; set; }
        public string DocTypeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
    public class DocumentTypeInsUpdt
    {
        [Range(0, int.MaxValue)]
        public int DocTypeID { get; set; }

        [Required, StringLength(100)]
        public string DocTypeName { get; set; } = string.Empty;
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; } = true;
    }
    public class DocumentTypeDetail : DocumentTypeList
    {
        public bool IsDefault { get; set; }
    }

    //===================================
    public class DocumentCategoryList
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool Active { get; set; }
        public int OrderNo { get; set; }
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
        public bool Active { get; set; } = true;
    }
    public class DocumentCategoryDetail : DocumentCategoryList
    {
        public string? Remark { get; set; }
        public int? AddBy { get; set; }
        public DateTime? AddDate { get; set; }
    }

    //===================================
    public class DocumentSubCategoryListRequest : MasterListRequest
    {
        [Range(1, int.MaxValue)]
        public int? CategoryID { get; set; }
    }
    public class DocumentSubCategoryListResult
    {
        public int SubCatID { get; set; }
        public string SubCatName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public bool Active { get; set; }
        public int? OrderNo { get; set; }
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
        public bool Active { get; set; } = true;
    }
    public class DocumentSubCategoryDetail : DocumentSubCategoryListResult
    {
        public string? Remark { get; set; }
        public long? AddBy { get; set; }
        public DateTime? AddDate { get; set; }
    }

    //===================================
    public class DocumentSubCategoryLevel2ListRequest : MasterListRequest
    {
        [Range(1, int.MaxValue)]
        public int? SubCatID { get; set; }
    }
    public class DocumentSubCategoryLevel2ListResult
    {
        public int SubCatID2 { get; set; }
        public string SubCatName2 { get; set; } = string.Empty;
        public int SubCatID { get; set; }
        public bool Active { get; set; }
        public int? OrderNo { get; set; }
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
        public bool Active { get; set; } = true;
    }
    public class DocumentSubCategoryLevel2Detail : DocumentSubCategoryLevel2ListResult
    {
        public string? Remark { get; set; }
        public long? AddBy { get; set; }
        public DateTime? AddDate { get; set; }
    }

    //===================================
    public class PriorityList
    {
        public int PriorityID { get; set; }
        public string PriorityName { get; set; } = string.Empty;
        public int? OrderNo { get; set; }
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
    public class PriorityDetail : PriorityList
    {
        public string? PriorityHTML { get; set; }
    }
}
