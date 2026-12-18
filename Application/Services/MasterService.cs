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


        public async Task<PagingMeta> GetUserListAsync(UserListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (request.SortColumnName?.Trim().ToLowerInvariant() is "emailid" or "username" or "loginactive")
                throw new AppException("The user list does not return the requested sort column.");

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);

            var result = await _dbService.GetUserListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> UserInsUpdtAsync(UserInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify user master data.", 403);

            if (role != LoginType.SuperAdmin && request.RoleID == (int)LoginType.SuperAdmin)
                throw new AppException("You are not authorized to assign the super admin role.", 403);

            var isCreate = request.EmployeeID == Guid.Empty;
            if (isCreate && request.UserLoginID != 0)
                throw new AppException("UserLoginID must be zero when creating a user.");

            if (!isCreate && request.UserLoginID <= 0)
                throw new AppException("UserLoginID is required when updating a user.");

            var result = await _dbService.UserInsUpdtAsync(request);

            var message = isCreate ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"User {message} successfully"),
                new { result.EmployeeID, result.UserLoginID });
        }
        public async Task<ResponseJson> GetUserDetailAsync(Guid EmployeeID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (EmployeeID == Guid.Empty)
                throw new AppException("EmployeeID is required.");

            var result = await _dbService.GetUserDetailAsync(EmployeeID)
                ?? throw new AppException("User not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteUserAsync(Guid EmployeeID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (EmployeeID == Guid.Empty)
                throw new AppException("EmployeeID is required.");

            if (!await _dbService.DeleteUserAsync(EmployeeID))
                throw new AppException("User not found.", 404);

            return new ResponseJson(new Meta(1, "User deleted successfully"));
        }


        public async Task<PagingMeta> GetCompanyListAsync(MasterListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetCompanyListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> CompanyInsUpdtAsync(CompanyInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.CompanyID;
            if (id < 0)
                throw new AppException("Company ID must be zero or positive.");

            var savedId = await _dbService.CompanyInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Company could not be added.", 500);

                throw new AppException("Company not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Company {message} successfully"), new { CompanyID = savedId });
        }
        public async Task<ResponseJson> GetCompanyDetailAsync(int CompanyID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (CompanyID <= 0)
                throw new AppException("Company ID must be positive.");

            var result = await _dbService.GetCompanyDetailAsync(CompanyID)
                ?? throw new AppException("Company not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteCompanyAsync(int CompanyID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (CompanyID <= 0)
                throw new AppException("Company ID must be positive.");

            if (!await _dbService.DeleteCompanyAsync(CompanyID))
                throw new AppException("Company not found.", 404);

            return new ResponseJson(new Meta(1, "Company deleted successfully"));
        }


        public async Task<PagingMeta> GetPlantListAsync(PlantListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetPlantListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> PlantInsUpdtAsync(PlantInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.PlantID;
            if (id < 0)
                throw new AppException("Plant ID must be zero or positive.");

            var savedId = await _dbService.PlantInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Plant could not be added.", 500);

                throw new AppException("Plant not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Plant {message} successfully"), new { PlantID = savedId });
        }
        public async Task<ResponseJson> GetPlantDetailAsync(int PlantID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (PlantID <= 0)
                throw new AppException("Plant ID must be positive.");

            var result = await _dbService.GetPlantDetailAsync(PlantID)
                ?? throw new AppException("Plant not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeletePlantAsync(int PlantID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (PlantID <= 0)
                throw new AppException("Plant ID must be positive.");

            if (!await _dbService.DeletePlantAsync(PlantID))
                throw new AppException("Plant not found.", 404);

            return new ResponseJson(new Meta(1, "Plant deleted successfully"));
        }


        public async Task<PagingMeta> GetDepartmentListAsync(MasterListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetDepartmentListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> DepartmentInsUpdtAsync(DepartmentInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.DepartmentID;
            if (id < 0)
                throw new AppException("Department ID must be zero or positive.");

            var savedId = await _dbService.DepartmentInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Department could not be added.", 500);

                throw new AppException("Department not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Department {message} successfully"), new { DepartmentID = savedId });
        }
        public async Task<ResponseJson> GetDepartmentDetailAsync(int DepartmentID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (DepartmentID <= 0)
                throw new AppException("Department ID must be positive.");

            var result = await _dbService.GetDepartmentDetailAsync(DepartmentID)
                ?? throw new AppException("Department not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteDepartmentAsync(int DepartmentID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (DepartmentID <= 0)
                throw new AppException("Department ID must be positive.");

            if (!await _dbService.DeleteDepartmentAsync(DepartmentID))
                throw new AppException("Department not found.", 404);

            return new ResponseJson(new Meta(1, "Department deleted successfully"));
        }


        public async Task<PagingMeta> GetDesignationListAsync(MasterListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetDesignationListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> DesignationInsUpdtAsync(DesignationInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.DesignationID;
            if (id < 0)
                throw new AppException("Designation ID must be zero or positive.");

            var savedId = await _dbService.DesignationInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Designation could not be added.", 500);

                throw new AppException("Designation not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Designation {message} successfully"), new { DesignationID = savedId });
        }
        public async Task<ResponseJson> GetDesignationDetailAsync(int DesignationID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (DesignationID <= 0)
                throw new AppException("Designation ID must be positive.");

            var result = await _dbService.GetDesignationDetailAsync(DesignationID)
                ?? throw new AppException("Designation not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteDesignationAsync(int DesignationID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (DesignationID <= 0)
                throw new AppException("Designation ID must be positive.");

            if (!await _dbService.DeleteDesignationAsync(DesignationID))
                throw new AppException("Designation not found.", 404);

            return new ResponseJson(new Meta(1, "Designation deleted successfully"));
        }


        public async Task<PagingMeta> GetDocumentTypeListAsync(MasterListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetDocumentTypeListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.DocTypeID;
            if (id < 0)
                throw new AppException("Document type ID must be zero or positive.");

            var savedId = await _dbService.DocumentTypeInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Document type could not be added.", 500);

                throw new AppException("Document type not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Document type {message} successfully"), new { DocTypeID = savedId });
        }
        public async Task<ResponseJson> GetDocumentTypeDetailAsync(int DocTypeID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (DocTypeID <= 0)
                throw new AppException("Document type ID must be positive.");

            var result = await _dbService.GetDocumentTypeDetailAsync(DocTypeID)
                ?? throw new AppException("Document type not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteDocumentTypeAsync(int DocTypeID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (DocTypeID <= 0)
                throw new AppException("Document type ID must be positive.");

            if (!await _dbService.DeleteDocumentTypeAsync(DocTypeID))
                throw new AppException("Document type not found.", 404);

            return new ResponseJson(new Meta(1, "Document type deleted successfully"));
        }


        public async Task<PagingMeta> GetDocumentCategoryListAsync(MasterListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetDocumentCategoryListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.CategoryID;
            if (id < 0)
                throw new AppException("Document category ID must be zero or positive.");

            var savedId = await _dbService.DocumentCategoryInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Document category could not be added.", 500);

                throw new AppException("Document category not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Document category {message} successfully"), new { CategoryID = savedId });
        }
        public async Task<ResponseJson> GetDocumentCategoryDetailAsync(int CategoryID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (CategoryID <= 0)
                throw new AppException("Document category ID must be positive.");

            var result = await _dbService.GetDocumentCategoryDetailAsync(CategoryID)
                ?? throw new AppException("Document category not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteDocumentCategoryAsync(int CategoryID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (CategoryID <= 0)
                throw new AppException("Document category ID must be positive.");

            if (!await _dbService.DeleteDocumentCategoryAsync(CategoryID))
                throw new AppException("Document category not found.", 404);

            return new ResponseJson(new Meta(1, "Document category deleted successfully"));
        }


        public async Task<PagingMeta> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetDocumentSubCategoryListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.SubCatID;
            if (id < 0)
                throw new AppException("Document subcategory ID must be zero or positive.");

            var savedId = await _dbService.DocumentSubCategoryInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Document subcategory could not be added.", 500);

                throw new AppException("Document subcategory not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Document subcategory {message} successfully"), new { SubCatID = savedId });
        }
        public async Task<ResponseJson> GetDocumentSubCategoryDetailAsync(int SubCatID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (SubCatID <= 0)
                throw new AppException("Document subcategory ID must be positive.");

            var result = await _dbService.GetDocumentSubCategoryDetailAsync(SubCatID)
                ?? throw new AppException("Document subcategory not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteDocumentSubCategoryAsync(int SubCatID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (SubCatID <= 0)
                throw new AppException("Document subcategory ID must be positive.");

            if (!await _dbService.DeleteDocumentSubCategoryAsync(SubCatID))
                throw new AppException("Document subcategory not found.", 404);

            return new ResponseJson(new Meta(1, "Document subcategory deleted successfully"));
        }


        public async Task<PagingMeta> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetDocumentSubCategoryLevel2ListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.SubCatID2;
            if (id < 0)
                throw new AppException("Level 2 document subcategory ID must be zero or positive.");

            var savedId = await _dbService.DocumentSubCategoryLevel2InsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Level 2 document subcategory could not be added.", 500);

                throw new AppException("Level 2 document subcategory not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Level 2 document subcategory {message} successfully"), new { SubCatID2 = savedId });
        }
        public async Task<ResponseJson> GetDocumentSubCategoryLevel2DetailAsync(int SubCatID2)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (SubCatID2 <= 0)
                throw new AppException("Level 2 document subcategory ID must be positive.");

            var result = await _dbService.GetDocumentSubCategoryLevel2DetailAsync(SubCatID2)
                ?? throw new AppException("Level 2 document subcategory not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeleteDocumentSubCategoryLevel2Async(int SubCatID2)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (SubCatID2 <= 0)
                throw new AppException("Level 2 document subcategory ID must be positive.");

            if (!await _dbService.DeleteDocumentSubCategoryLevel2Async(SubCatID2))
                throw new AppException("Level 2 document subcategory not found.", 404);

            return new ResponseJson(new Meta(1, "Level 2 document subcategory deleted successfully"));
        }


        public async Task<PagingMeta> GetPriorityListAsync(MasterListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);
            var result = await _dbService.GetPriorityListAsync(request);

            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> PriorityInsUpdtAsync(PriorityInsUpdt request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            var id = request.PriorityID;
            if (id < 0)
                throw new AppException("Priority ID must be zero or positive.");

            var savedId = await _dbService.PriorityInsUpdtAsync(request);
            if (savedId <= 0)
            {
                if (id == 0)
                    throw new AppException("Priority could not be added.", 500);

                throw new AppException("Priority not found.", 404);
            }

            var message = id == 0 ? "added" : "updated";
            return new ResponseJson(new Meta(1, $"Priority {message} successfully"), new { PriorityID = savedId });
        }
        public async Task<ResponseJson> GetPriorityDetailAsync(int PriorityID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            if (PriorityID <= 0)
                throw new AppException("Priority ID must be positive.");

            var result = await _dbService.GetPriorityDetailAsync(PriorityID)
                ?? throw new AppException("Priority not found.", 404);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<ResponseJson> DeletePriorityAsync(int PriorityID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (_currentUserService.GetTenantId() <= 0)
                throw new AppException("Tenant access is required.", 403);

            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to modify master data.", 403);

            if (PriorityID <= 0)
                throw new AppException("Priority ID must be positive.");

            if (!await _dbService.DeletePriorityAsync(PriorityID))
                throw new AppException("Priority not found.", 404);

            return new ResponseJson(new Meta(1, "Priority deleted successfully"));
        }
    }
}
