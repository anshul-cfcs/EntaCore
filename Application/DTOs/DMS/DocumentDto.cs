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


    public class ImprovementListRequest
    {
        
    }
    public class ImprovementListResult
    {
        
    }
}
