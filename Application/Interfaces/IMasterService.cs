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
        Task<ResponseJson> DeletePlantAsync(int PlantID);

        Task<PagingMeta> GetDepartmentListAsync(MasterListRequest request);
        Task<ResponseJson> DepartmentInsUpdtAsync(DepartmentInsUpdt request);
        Task<ResponseJson> DeleteDepartmentAsync(int DepartmentID);

        Task<ResponseJson> GetDesignationListAsync(MasterListRequest request);
        Task<ResponseJson> DesignationInsUpdtAsync(DesignationInsUpdt request);
        Task<ResponseJson> DeleteDesignationAsync(int DesignationID);

        Task<ResponseJson> GetDocumentTypeListAsync(MasterListRequest request);
        Task<ResponseJson> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request);
        Task<ResponseJson> DeleteDocumentTypeAsync(int DocTypeID);

        Task<ResponseJson> GetDocumentCategoryListAsync(MasterListRequest request);
        Task<ResponseJson> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request);
        Task<ResponseJson> DeleteDocumentCategoryAsync(int CategoryID);

        Task<PagingMeta> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request);
        Task<ResponseJson> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request);
        Task<ResponseJson> DeleteDocumentSubCategoryAsync(int SubCatID);

        Task<PagingMeta> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request);
        Task<ResponseJson> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request);
        Task<ResponseJson> DeleteDocumentSubCategoryLevel2Async(int SubCatID2);

        Task<ResponseJson> GetPriorityListAsync(MasterListRequest request);
        Task<ResponseJson> PriorityInsUpdtAsync(PriorityInsUpdt request);
        Task<ResponseJson> DeletePriorityAsync(int PriorityID);
    }
}
