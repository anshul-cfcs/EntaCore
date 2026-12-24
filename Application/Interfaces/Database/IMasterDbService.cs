using Application.DTOs;
using Domain.CommonModels;

namespace Application.Interfaces.Database
{
    public interface IMasterDbService
    {
        Task<PagedResult<UserList>> GetUserListAsync(UserListRequest request);
        Task<UserInsUpdtResult> UserInsUpdtAsync(UserInsUpdt request);
        Task<UserDetail?> GetUserDetailAsync(Guid EmployeeID);
        Task<bool> DeleteUserAsync(Guid EmployeeID);

        Task<PagedResult<CompanyList>> GetCompanyListAsync(MasterListRequest request);
        Task<int> CompanyInsUpdtAsync(CompanyInsUpdt request);
        Task<CompanyDetail?> GetCompanyDetailAsync(int CompanyID);
        Task<bool> DeleteCompanyAsync(int CompanyID);

        Task<PagedResult<PlantListResult>> GetPlantListAsync(PlantListRequest request);
        Task<int> PlantInsUpdtAsync(PlantInsUpdt request);
        Task<bool> DeletePlantAsync(int PlantID);

        Task<PagedResult<DepartmentList>> GetDepartmentListAsync(MasterListRequest request);
        Task<int> DepartmentInsUpdtAsync(DepartmentInsUpdt request);
        Task<bool> DeleteDepartmentAsync(int DepartmentID);

        Task<IReadOnlyList<DesignationList>> GetDesignationListAsync(MasterListRequest request);
        Task<int> DesignationInsUpdtAsync(DesignationInsUpdt request);
        Task<bool> DeleteDesignationAsync(int DesignationID);

        Task<IReadOnlyList<DocumentTypeList>> GetDocumentTypeListAsync(MasterListRequest request);
        Task<int> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request);
        Task<bool> DeleteDocumentTypeAsync(int DocTypeID);

        Task<IReadOnlyList<DocumentCategoryList>> GetDocumentCategoryListAsync(MasterListRequest request);
        Task<int> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request);
        Task<bool> DeleteDocumentCategoryAsync(int CategoryID);

        Task<PagedResult<DocumentSubCategoryListResult>> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request);
        Task<int> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request);
        Task<bool> DeleteDocumentSubCategoryAsync(int SubCatID);

        Task<PagedResult<DocumentSubCategoryLevel2ListResult>> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request);
        Task<int> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request);
        Task<bool> DeleteDocumentSubCategoryLevel2Async(int SubCatID2);

        Task<IReadOnlyList<PriorityList>> GetPriorityListAsync(MasterListRequest request);
        Task<int> PriorityInsUpdtAsync(PriorityInsUpdt request);
        Task<bool> DeletePriorityAsync(int PriorityID);
    }
}
