using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Domain.CommonModels;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Services
{
    public class MasterService : IMasterService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IMasterDbService _dbService;

        public MasterService(ICurrentUserService currentUserService, IMasterDbService dbService)
        {
            _currentUserService = currentUserService;
            _dbService = dbService;
        }

        public Task<PagingMeta> GetCompanyListAsync(MasterListRequest request) => GetListAsync(request, () => _dbService.GetCompanyListAsync(request));
        public Task<ResponseJson> CompanyInsUpdtAsync(CompanyInsUpdt request) => SaveAsync(request.CompanyID, "Company", () => _dbService.CompanyInsUpdtAsync(request), id => new { CompanyID = id });
        public Task<ResponseJson> GetCompanyDetailAsync(int CompanyID) => GetDetailAsync(CompanyID, "Company", () => _dbService.GetCompanyDetailAsync(CompanyID));
        public Task<ResponseJson> DeleteCompanyAsync(int CompanyID) => DeleteAsync(CompanyID, "Company", () => _dbService.DeleteCompanyAsync(CompanyID));


        public Task<PagingMeta> GetPlantListAsync(PlantListRequest request) => GetListAsync(request, () => _dbService.GetPlantListAsync(request));
        public Task<ResponseJson> PlantInsUpdtAsync(PlantInsUpdt request) => SaveAsync(request.PlantID, "Plant", () => _dbService.PlantInsUpdtAsync(request), id => new { PlantID = id });
        public Task<ResponseJson> GetPlantDetailAsync(int PlantID) => GetDetailAsync(PlantID, "Plant", () => _dbService.GetPlantDetailAsync(PlantID));
        public Task<ResponseJson> DeletePlantAsync(int PlantID) => DeleteAsync(PlantID, "Plant", () => _dbService.DeletePlantAsync(PlantID));


        public Task<PagingMeta> GetDepartmentListAsync(MasterListRequest request) => GetListAsync(request, () => _dbService.GetDepartmentListAsync(request));
        public Task<ResponseJson> DepartmentInsUpdtAsync(DepartmentInsUpdt request) => SaveAsync(request.DepartmentID, "Department", () => _dbService.DepartmentInsUpdtAsync(request), id => new { DepartmentID = id });
        public Task<ResponseJson> GetDepartmentDetailAsync(int DepartmentID) => GetDetailAsync(DepartmentID, "Department", () => _dbService.GetDepartmentDetailAsync(DepartmentID));
        public Task<ResponseJson> DeleteDepartmentAsync(int DepartmentID) => DeleteAsync(DepartmentID, "Department", () => _dbService.DeleteDepartmentAsync(DepartmentID));


        public Task<PagingMeta> GetDesignationListAsync(MasterListRequest request) => GetListAsync(request, () => _dbService.GetDesignationListAsync(request));
        public Task<ResponseJson> DesignationInsUpdtAsync(DesignationInsUpdt request) => SaveAsync(request.DesignationID, "Designation", () => _dbService.DesignationInsUpdtAsync(request), id => new { DesignationID = id });
        public Task<ResponseJson> GetDesignationDetailAsync(int DesignationID) => GetDetailAsync(DesignationID, "Designation", () => _dbService.GetDesignationDetailAsync(DesignationID));
        public Task<ResponseJson> DeleteDesignationAsync(int DesignationID) => DeleteAsync(DesignationID, "Designation", () => _dbService.DeleteDesignationAsync(DesignationID));


        public Task<PagingMeta> GetDocumentTypeListAsync(MasterListRequest request) => GetListAsync(request, () => _dbService.GetDocumentTypeListAsync(request));
        public Task<ResponseJson> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request) => SaveAsync(request.DocTypeID, "Document type", () => _dbService.DocumentTypeInsUpdtAsync(request), id => new { DocTypeID = id });
        public Task<ResponseJson> GetDocumentTypeDetailAsync(int DocTypeID) => GetDetailAsync(DocTypeID, "Document type", () => _dbService.GetDocumentTypeDetailAsync(DocTypeID));
        public Task<ResponseJson> DeleteDocumentTypeAsync(int DocTypeID) => DeleteAsync(DocTypeID, "Document type", () => _dbService.DeleteDocumentTypeAsync(DocTypeID));


        public Task<PagingMeta> GetDocumentCategoryListAsync(MasterListRequest request) => GetListAsync(request, () => _dbService.GetDocumentCategoryListAsync(request));
        public Task<ResponseJson> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request) => SaveAsync(request.CategoryID, "Document category", () => _dbService.DocumentCategoryInsUpdtAsync(request), id => new { CategoryID = id });
        public Task<ResponseJson> GetDocumentCategoryDetailAsync(int CategoryID) => GetDetailAsync(CategoryID, "Document category", () => _dbService.GetDocumentCategoryDetailAsync(CategoryID));
        public Task<ResponseJson> DeleteDocumentCategoryAsync(int CategoryID) => DeleteAsync(CategoryID, "Document category", () => _dbService.DeleteDocumentCategoryAsync(CategoryID));


        public Task<PagingMeta> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request) => GetListAsync(request, () => _dbService.GetDocumentSubCategoryListAsync(request));
        public Task<ResponseJson> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request) => SaveAsync(request.SubCatID, "Document subcategory", () => _dbService.DocumentSubCategoryInsUpdtAsync(request), id => new { SubCatID = id });
        public Task<ResponseJson> GetDocumentSubCategoryDetailAsync(int SubCatID) => GetDetailAsync(SubCatID, "Document subcategory", () => _dbService.GetDocumentSubCategoryDetailAsync(SubCatID));
        public Task<ResponseJson> DeleteDocumentSubCategoryAsync(int SubCatID) => DeleteAsync(SubCatID, "Document subcategory", () => _dbService.DeleteDocumentSubCategoryAsync(SubCatID));


        public Task<PagingMeta> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request) => GetListAsync(request, () => _dbService.GetDocumentSubCategoryLevel2ListAsync(request));
        public Task<ResponseJson> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request) => SaveAsync(request.SubCatID2, "Level 2 document subcategory", () => _dbService.DocumentSubCategoryLevel2InsUpdtAsync(request), id => new { SubCatID2 = id });
        public Task<ResponseJson> GetDocumentSubCategoryLevel2DetailAsync(int SubCatID2) => GetDetailAsync(SubCatID2, "Level 2 document subcategory", () => _dbService.GetDocumentSubCategoryLevel2DetailAsync(SubCatID2));
        public Task<ResponseJson> DeleteDocumentSubCategoryLevel2Async(int SubCatID2) => DeleteAsync(SubCatID2, "Level 2 document subcategory", () => _dbService.DeleteDocumentSubCategoryLevel2Async(SubCatID2));


        public Task<PagingMeta> GetPriorityListAsync(MasterListRequest request) => GetListAsync(request, () => _dbService.GetPriorityListAsync(request));
        public Task<ResponseJson> PriorityInsUpdtAsync(PriorityInsUpdt request) => SaveAsync(request.PriorityID, "Priority", () => _dbService.PriorityInsUpdtAsync(request), id => new { PriorityID = id });
        public Task<ResponseJson> GetPriorityDetailAsync(int PriorityID) => GetDetailAsync(PriorityID, "Priority", () => _dbService.GetPriorityDetailAsync(PriorityID));
        public Task<ResponseJson> DeletePriorityAsync(int PriorityID) => DeleteAsync(PriorityID, "Priority", () => _dbService.DeletePriorityAsync(PriorityID));


        private async Task<PagingMeta> GetListAsync<T>(MasterListRequest request, Func<Task<PagedResult<T>>> getList)
        {
            RequireTenantAccess();

            request.PageNo = Math.Max(request.PageNo, 1);
            request.PageSize = request.PageSize > 0 ? request.PageSize : 10;
            var result = await getList();

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        private async Task<ResponseJson> SaveAsync(int id, string entityName, Func<Task<int>> save, Func<int, object> makeResult)
        {
            RequireWriteAccess();
            if (id < 0)
                throw new AppException($"{entityName} ID must be zero or positive.");

            var savedId = await save();
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException($"{entityName} could not be added.", 500);

                throw new AppException($"{entityName} not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"{entityName} {message} successfully"), makeResult(savedId));
        }
        private async Task<ResponseJson> GetDetailAsync<T>(int id, string entityName, Func<Task<T?>> getDetail)
            where T : class
        {
            RequireTenantAccess();
            ValidateExistingId(id, entityName);

            var result = await getDetail() ?? throw new AppException($"{entityName} not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        private async Task<ResponseJson> DeleteAsync(int id, string entityName, Func<Task<bool>> delete)
        {
            RequireWriteAccess();
            ValidateExistingId(id, entityName);

            if (!await delete())
                throw new AppException($"{entityName} not found.", 404);

            return new ResponseJson(new Meta(1, $"{entityName} deleted successfully"));
        }
        private static void ValidateExistingId(int id, string entityName)
        {
            if (id <= 0)
                throw new AppException($"{entityName} ID must be positive.");
        }
        private void RequireTenantAccess()
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);
        }
        private void RequireWriteAccess()
        {
            RequireTenantAccess();

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);
        }
    }
}
