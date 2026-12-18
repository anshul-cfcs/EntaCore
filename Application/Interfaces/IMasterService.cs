using Application.DTOs;
using Domain.CommonModels;

namespace Application.Interfaces
{
    public interface IMasterService
    {
        Task<PagingMeta> GetUserListAsync(UserListRequest request);
        Task<ResponseJson> UserInsUpdtAsync(UserInsUpdt request);
        Task<ResponseJson> GetUserDetailAsync(Guid EmployeeID);
        Task<ResponseJson> DeleteUserAsync(Guid EmployeeID);

        Task<PagingMeta> GetCompanyListAsync(MasterListRequest request);
        Task<ResponseJson> CompanyInsUpdtAsync(CompanyInsUpdt request);
        Task<ResponseJson> GetCompanyDetailAsync(int CompanyID);
        Task<ResponseJson> DeleteCompanyAsync(int CompanyID);

        Task<PagingMeta> GetPlantListAsync(PlantListRequest request);
        Task<ResponseJson> PlantInsUpdtAsync(PlantInsUpdt request);
        Task<ResponseJson> GetPlantDetailAsync(int PlantID);
        Task<ResponseJson> DeletePlantAsync(int PlantID);

        Task<PagingMeta> GetDepartmentListAsync(MasterListRequest request);
        Task<ResponseJson> DepartmentInsUpdtAsync(DepartmentInsUpdt request);
        Task<ResponseJson> GetDepartmentDetailAsync(int DepartmentID);
        Task<ResponseJson> DeleteDepartmentAsync(int DepartmentID);

        Task<PagingMeta> GetDesignationListAsync(MasterListRequest request);
        Task<ResponseJson> DesignationInsUpdtAsync(DesignationInsUpdt request);
        Task<ResponseJson> GetDesignationDetailAsync(int DesignationID);
        Task<ResponseJson> DeleteDesignationAsync(int DesignationID);

        Task<PagingMeta> GetDocumentTypeListAsync(MasterListRequest request);
        Task<ResponseJson> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request);
        Task<ResponseJson> GetDocumentTypeDetailAsync(int DocTypeID);
        Task<ResponseJson> DeleteDocumentTypeAsync(int DocTypeID);

        Task<PagingMeta> GetDocumentCategoryListAsync(MasterListRequest request);
        Task<ResponseJson> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request);
        Task<ResponseJson> GetDocumentCategoryDetailAsync(int CategoryID);
        Task<ResponseJson> DeleteDocumentCategoryAsync(int CategoryID);

        Task<PagingMeta> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request);
        Task<ResponseJson> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request);
        Task<ResponseJson> GetDocumentSubCategoryDetailAsync(int SubCatID);
        Task<ResponseJson> DeleteDocumentSubCategoryAsync(int SubCatID);

        Task<PagingMeta> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request);
        Task<ResponseJson> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request);
        Task<ResponseJson> GetDocumentSubCategoryLevel2DetailAsync(int SubCatID2);
        Task<ResponseJson> DeleteDocumentSubCategoryLevel2Async(int SubCatID2);

        Task<PagingMeta> GetPriorityListAsync(MasterListRequest request);
        Task<ResponseJson> PriorityInsUpdtAsync(PriorityInsUpdt request);
        Task<ResponseJson> GetPriorityDetailAsync(int PriorityID);
        Task<ResponseJson> DeletePriorityAsync(int PriorityID);
    }
}
