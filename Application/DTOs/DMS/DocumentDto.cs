using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs.DMS
{
    public class DocumentDto
    {
    }


    public class DocumentListRequest
    {
        public int CompanyID { get; set; }
        public int PlantID { get; set; }
        public int DepartmentID { get; set; }
        public int CategoryID { get; set; }
        public int SubCategoryID { get; set; }
        public int SubCategoryLevel2ID { get; set; }
        public int StatusID { get; set; }
        public DateOnly DocValidUpto { get; set; }
        public DateOnly DocUploadFrom { get; set; }
        public DateOnly DocUploadUpto { get; set; }
        public Guid UploadByID { get; set; }
        public int Status { get; set; } = 2;
        public string SearchString { get; set; } = "";
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string SortColumnName { get; set; } = "";
        public bool SortDirection { get; set; } = false;
    }
    public class DocumentListResult
    {
        public Guid DocumentID { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string PlantName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string SubCatName { get; set; } = string.Empty;
        public string SubCatName2 { get; set; } = string.Empty;
        public string DocumentValidUpto { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public string ApprovalByName { get; set; } = string.Empty;
        public string ApprovalDate { get; set; } = string.Empty;
        public string ApprovalRemark { get; set; } = string.Empty;
        public string DocumentVersion { get; set; } = string.Empty;
        public string FileCount { get; set; } = string.Empty;
        public string StatusName { get; set; } = string.Empty;
        public string StatusHTML { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public string UpdatedByName { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
    public class DocumentInsUpdtRequest
    {
        public Guid DocumentID { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public int CompanyID { get; set; }
        public int PlantID { get; set; }
        public int DepartmentID { get; set; }
        public int CategoryID { get; set; }
        public int SubCatID { get; set; }
        public int SubCatID2 { get; set; }
        public DateOnly DocumentValidUpto { get; set; }
        public string Remark { get; set; } = string.Empty;
        public int FileCount { get; set; }
        public List<DocumentFileJson> FileJson { get; set; } = new();
    }
    public class DocumentFileJson
    {
        public Guid DocumentID { get; set; }
        public DocumentFileObj File { get; set; }
    }
    public class DocumentFileObj
    {
        public Guid FileID { get; set; } = Guid.Empty;
        public int DocTypeID { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileBase64 { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public DateOnly ValidUpto { get; set; }
        public int OrderNo { get; set; }
        public double FileSize { get; set; }

    }
    public class DocumentDetailResult
    {
        public Guid DocumentID { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int PlantID { get; set; }
        public string PlantName { get; set; } = string.Empty;
        public int DepartmentID { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int? SubCatID { get; set; }
        public string SubCatName { get; set; } = string.Empty;
        public int? SubCatID2 { get; set; }
        public string SubCatName2 { get; set; } = string.Empty;
        public string DocumentValidUpto { get; set; } = string.Empty;
        public string Remark { get; set; } = string.Empty;
        public string ApprovalByName { get; set; } = string.Empty;
        public string ApprovalDate { get; set; } = string.Empty;
        public string ApprovalRemark { get; set; } = string.Empty;
        public string DocumentVersion { get; set; } = string.Empty;
        public string FileCount { get; set; } = string.Empty;
        public int? Status { get; set; }
        public bool IsActive { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public string StatusHTML { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public string UpdatedByName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<DocumentFileDetailResult> Files { get; set; } = new();
    }
    public class DocumentFileDetailResult
    {
        public Guid DocumentID { get; set; }
        public Guid FileID { get; set; }
        public string DocTypeName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public DateTime? ValidUpto { get; set; }
        public decimal? FileSize { get; set; }
        public short? FileVersion { get; set; }
        public string? ApprovalByName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovalRemark { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedByName { get; set; }
        public bool IsActive { get; set; }
        public int? Status { get; set; }
        public string? StatusName { get; set; }
        public string? StatusHTML { get; set; }
    }

    public class DocumentAccessLogUpdtRequest
    {
        public Guid DocumentID { get; set; }
        public Guid FileID { get; set; }
    }

    public class DocumentAccessLogListRequest
    {
        public int CompanyID { get; set; }
        public int PlantID { get; set; }
        public int DepartmentID { get; set; }
        public int DocTypeID { get; set; }
        public int CategoryID { get; set; }
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortColumnName { get; set; }
        public bool SortDirection { get; set; }
    }
    public class DocumentUpdateLogListResult
    {
        public Guid LogID { get; set; }
        public Guid DocumentID { get; set; }
        public int VersionNo { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class DocumentAccessLogListResult
    {
        public Guid AccessLogID { get; set; }
        public Guid FileID { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public string? IP { get; set; }
        public Guid DocumentID { get; set; }
        public string DocumentName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string PlantName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public string? CategoryName { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovalRemark { get; set; }
        public short? DocumentVersion { get; set; }
        public short? FileCount { get; set; }
        public int? Status { get; set; }
        public string? StatusName { get; set; }
        public string? StatusHTML { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? AccessByName { get; set; }
    }

    public class ImprovementListRequest
    {
        public int CompanyID { get; set; }
        public int PlantID { get; set; }
        public int DepartmentID { get; set; }
        public DateOnly UploadFrom { get; set; } = DateOnly.MinValue;
        public DateOnly UploadUpto { get; set; } = DateOnly.MaxValue;
        public Guid UploadByID { get; set; }
        public int IsLock { get; set; } = 2;
        public string? SearchString { get; set; }
        public int PageNo { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortColumnName { get; set; }
        public bool SortDirection { get; set; }
    }
    public class ImprovementListResult
    {
        public Guid ImprovementID { get; set; }
        public string? ImprovementTitle { get; set; }
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int PlantID { get; set; }
        public string PlantName { get; set; } = string.Empty;
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public bool IsActive { get; set; }
        public bool? IsLock { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedByName { get; set; }
    }
    public class ImprovementInsUpdtRequest
    {
        public Guid ImprovementID { get; set; }
        public string ImprovementTitle { get; set; } = string.Empty;
        public int CompanyID { get; set; }
        public int PlantID { get; set; }
        public int DepartmentID { get; set; }
        public string? Description { get; set; }
        public List<ImprovementDocFileJson> FileJson { get; set; } = new();
    }
    public class ImprovementDocFileJson
    {
        public ImprovementDocFileObj? File { get; set; }
    }
    public class ImprovementDocFileObj
    {
        public Guid FileID { get; set; }
        public int DocTypeID { get; set; }
        public string FileBase64 { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
    }
    public class ImprovementDetailResult
    {
        public Guid ImprovementID { get; set; }
        public string? ImprovementTitle { get; set; }
        public int CompanyID { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public int PlantID { get; set; }
        public string PlantName { get; set; } = string.Empty;
        public int? DepartmentID { get; set; }
        public string? DepartmentName { get; set; }
        public string ActiveText { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedByName { get; set; }
        public List<ImprovementFileDetailResult> Files { get; set; } = new();
    }
    public class ImprovementFileDetailResult
    {
        public Guid ImprovementID { get; set; }
        public Guid FileID { get; set; }
        public string DocTypeName { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedByName { get; set; }
        public bool IsActive { get; set; }
    }
}
