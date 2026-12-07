using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Dapper;
using Domain.CommonModels;
using Domain.Exceptions;
using Infrastructure.Helpers;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infrastructure.Services
{
    public class MasterDbService : IMasterDbService
    {
        private readonly ITenantDapperConnectionFactory _connectionFactory;
        private readonly ICurrentUserService _currentUserService;

        public MasterDbService(ITenantDapperConnectionFactory connectionFactory, ICurrentUserService currentUserService)
        {
            _connectionFactory = connectionFactory;
            _currentUserService = currentUserService;
        }

        public Task<PagedResult<CompanyList>> GetCompanyListAsync(MasterListRequest request) => GetListAsync<CompanyList>(StoredProcudures.Master.CompanyList, request);
        public Task<int> CompanyInsUpdtAsync(CompanyInsUpdt request) => SaveAsync(StoredProcudures.Master.CompanyInsUpdt, request);
        public Task<CompanyDetail?> GetCompanyDetailAsync(int CompanyID) => GetDetailAsync<CompanyDetail>(StoredProcudures.Master.CompanyDetail, new { CompanyID });
        public Task<bool> DeleteCompanyAsync(int CompanyID) => DeleteAsync(StoredProcudures.Master.CompanyDelete, new { CompanyID });


        public Task<PagedResult<PlantListResult>> GetPlantListAsync(PlantListRequest request) => GetListAsync<PlantListResult>(StoredProcudures.Master.PlantList, request, new { request.CompanyID });
        public Task<int> PlantInsUpdtAsync(PlantInsUpdt request) => SaveAsync(StoredProcudures.Master.PlantInsUpdt, request);
        public Task<PlantDetail?> GetPlantDetailAsync(int PlantID) => GetDetailAsync<PlantDetail>(StoredProcudures.Master.PlantDetail, new { PlantID });
        public Task<bool> DeletePlantAsync(int PlantID) => DeleteAsync(StoredProcudures.Master.PlantDelete, new { PlantID });


        public Task<PagedResult<DepartmentList>> GetDepartmentListAsync(MasterListRequest request) => GetListAsync<DepartmentList>(StoredProcudures.Master.DepartmentList, request);
        public Task<int> DepartmentInsUpdtAsync(DepartmentInsUpdt request) => SaveAsync(StoredProcudures.Master.DepartmentInsUpdt, request);
        public Task<DepartmentDetail?> GetDepartmentDetailAsync(int DepartmentID) => GetDetailAsync<DepartmentDetail>(StoredProcudures.Master.DepartmentDetail, new { DepartmentID });
        public Task<bool> DeleteDepartmentAsync(int DepartmentID) => DeleteAsync(StoredProcudures.Master.DepartmentDelete, new { DepartmentID });

        public Task<PagedResult<DesignationList>> GetDesignationListAsync(MasterListRequest request) => GetListAsync<DesignationList>(StoredProcudures.Master.DesignationList, request);
        public Task<int> DesignationInsUpdtAsync(DesignationInsUpdt request) => SaveAsync(StoredProcudures.Master.DesignationInsUpdt, request);
        public Task<DesignationDetail?> GetDesignationDetailAsync(int DesignationID) => GetDetailAsync<DesignationDetail>(StoredProcudures.Master.DesignationDetail, new { DesignationID });
        public Task<bool> DeleteDesignationAsync(int DesignationID) => DeleteAsync(StoredProcudures.Master.DesignationDelete, new { DesignationID });


        public Task<PagedResult<DocumentTypeList>> GetDocumentTypeListAsync(MasterListRequest request) => GetListAsync<DocumentTypeList>(StoredProcudures.Master.DocumentTypeList, request);
        public Task<int> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request) => SaveAsync(StoredProcudures.Master.DocumentTypeInsUpdt, request);
        public Task<DocumentTypeDetail?> GetDocumentTypeDetailAsync(int DocTypeID) => GetDetailAsync<DocumentTypeDetail>(StoredProcudures.Master.DocumentTypeDetail, new { DocTypeID });
        public Task<bool> DeleteDocumentTypeAsync(int DocTypeID) => DeleteAsync(StoredProcudures.Master.DocumentTypeDelete, new { DocTypeID });


        public Task<PagedResult<DocumentCategoryList>> GetDocumentCategoryListAsync(MasterListRequest request) => GetListAsync<DocumentCategoryList>(StoredProcudures.Master.DocumentCategoryList, request);
        public Task<int> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request) => SaveAsync(StoredProcudures.Master.DocumentCategoryInsUpdt, request);
        public Task<DocumentCategoryDetail?> GetDocumentCategoryDetailAsync(int CategoryID) => GetDetailAsync<DocumentCategoryDetail>(StoredProcudures.Master.DocumentCategoryDetail, new { CategoryID });
        public Task<bool> DeleteDocumentCategoryAsync(int CategoryID) => DeleteAsync(StoredProcudures.Master.DocumentCategoryDelete, new { CategoryID });


        public Task<PagedResult<DocumentSubCategoryListResult>> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request) => GetListAsync<DocumentSubCategoryListResult>(StoredProcudures.Master.DocumentSubCategoryList, request, new { request.CategoryID });
        public Task<int> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request) => SaveAsync(StoredProcudures.Master.DocumentSubCategoryInsUpdt, request);
        public Task<DocumentSubCategoryDetail?> GetDocumentSubCategoryDetailAsync(int SubCatID) => GetDetailAsync<DocumentSubCategoryDetail>(StoredProcudures.Master.DocumentSubCategoryDetail, new { SubCatID });
        public Task<bool> DeleteDocumentSubCategoryAsync(int SubCatID) => DeleteAsync(StoredProcudures.Master.DocumentSubCategoryDelete, new { SubCatID });


        public Task<PagedResult<DocumentSubCategoryLevel2ListResult>> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request)
            => GetListAsync<DocumentSubCategoryLevel2ListResult>(StoredProcudures.Master.DocumentSubCategoryLevel2List, request, new { request.SubCatID });
        public Task<int> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request) => SaveAsync(StoredProcudures.Master.DocumentSubCategoryLevel2InsUpdt, request);
        public Task<DocumentSubCategoryLevel2Detail?> GetDocumentSubCategoryLevel2DetailAsync(int SubCatID2) => GetDetailAsync<DocumentSubCategoryLevel2Detail>(StoredProcudures.Master.DocumentSubCategoryLevel2Detail, new { SubCatID2 });
        public Task<bool> DeleteDocumentSubCategoryLevel2Async(int SubCatID2) => DeleteAsync(StoredProcudures.Master.DocumentSubCategoryLevel2Delete, new { SubCatID2 });


        public Task<PagedResult<PriorityList>> GetPriorityListAsync(MasterListRequest request) => GetListAsync<PriorityList>(StoredProcudures.Master.PriorityList, request);
        public Task<int> PriorityInsUpdtAsync(PriorityInsUpdt request) => SaveAsync(StoredProcudures.Master.PriorityInsUpdt, request);
        public Task<PriorityDetail?> GetPriorityDetailAsync(int PriorityID) => GetDetailAsync<PriorityDetail>(StoredProcudures.Master.PriorityDetail, new { PriorityID });
        public Task<bool> DeletePriorityAsync(int PriorityID) => DeleteAsync(StoredProcudures.Master.PriorityDelete, new { PriorityID });


        private Task<PagedResult<T>> GetListAsync<T>(string procedure, MasterListRequest request, object? filters = null)
        {
            var parameters = new DynamicParameters(new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection
            });
            if (filters is not null)
                parameters.AddDynamicParams(filters);

            return ExecuteAsync(parameters, async (connection, args) =>
            {
                using var results = await connection.QueryMultipleAsync(procedure, args,
                    commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<T>();
                return new PagedResult<T>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
            });
        }
        private Task<T?> GetDetailAsync<T>(string procedure, object key) where T : class
            => ExecuteAsync(new DynamicParameters(key), (connection, args) =>
                connection.QuerySingleOrDefaultAsync<T>(procedure, args, commandType: CommandType.StoredProcedure));
        private Task<int> SaveAsync(string procedure, object request)
            => ExecuteAsync(new DynamicParameters(request), (connection, args) =>
                connection.QuerySingleAsync<int>(procedure, args, commandType: CommandType.StoredProcedure));
        private Task<bool> DeleteAsync(string procedure, object key)
            => ExecuteAsync(new DynamicParameters(key), (connection, args) =>
                connection.QuerySingleAsync<bool>(procedure, args, commandType: CommandType.StoredProcedure));
        private async Task<T> ExecuteAsync<T>(DynamicParameters parameters, Func<IDbConnection, DynamicParameters, Task<T>> query)
        {
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await query(connection, parameters);
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new AppException(ex.Message, ex.State == 10 ? 401 : 400);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new AppException("A master record with the same key already exists.", 409);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new AppException("The operation conflicts with related master data.", 409);
            }
        }
    }
}
