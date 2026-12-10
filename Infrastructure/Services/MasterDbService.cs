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
        private readonly IDapperConnectionFactory _coreConnectionFactory;
        private readonly ICurrentUserService _currentUserService;

        public MasterDbService(ITenantDapperConnectionFactory connectionFactory, IDapperConnectionFactory coreConnectionFactory, ICurrentUserService currentUserService)
        {
            _connectionFactory = connectionFactory;
            _coreConnectionFactory = coreConnectionFactory;
            _currentUserService = currentUserService;
        }

        public async Task<PagedResult<CompanyList>> GetCompanyListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.CompanyList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<CompanyList>();

                return new PagedResult<CompanyList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> CompanyInsUpdtAsync(CompanyInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.CompanyInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<CompanyDetail?> GetCompanyDetailAsync(int CompanyID)
        {
            var parameters = new
            {
                CompanyID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<CompanyDetail>(
                    StoredProcudures.Master.CompanyDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteCompanyAsync(int CompanyID)
        {
            var parameters = new
            {
                CompanyID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.CompanyDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<PlantListResult>> GetPlantListAsync(PlantListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                request.CompanyID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.PlantList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<PlantListResult>();

                return new PagedResult<PlantListResult>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> PlantInsUpdtAsync(PlantInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.PlantInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<PlantDetail?> GetPlantDetailAsync(int PlantID)
        {
            var parameters = new
            {
                PlantID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<PlantDetail>(
                    StoredProcudures.Master.PlantDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeletePlantAsync(int PlantID)
        {
            var parameters = new
            {
                PlantID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.PlantDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<DepartmentList>> GetDepartmentListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.DepartmentList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<DepartmentList>();

                return new PagedResult<DepartmentList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> DepartmentInsUpdtAsync(DepartmentInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.DepartmentInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<DepartmentDetail?> GetDepartmentDetailAsync(int DepartmentID)
        {
            var parameters = new
            {
                DepartmentID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<DepartmentDetail>(
                    StoredProcudures.Master.DepartmentDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteDepartmentAsync(int DepartmentID)
        {
            var parameters = new
            {
                DepartmentID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.DepartmentDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<DesignationList>> GetDesignationListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.DesignationList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<DesignationList>();

                return new PagedResult<DesignationList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> DesignationInsUpdtAsync(DesignationInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.DesignationInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<DesignationDetail?> GetDesignationDetailAsync(int DesignationID)
        {
            var parameters = new
            {
                DesignationID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<DesignationDetail>(
                    StoredProcudures.Master.DesignationDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteDesignationAsync(int DesignationID)
        {
            var parameters = new
            {
                DesignationID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.DesignationDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<DocumentTypeList>> GetDocumentTypeListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.DocumentTypeList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<DocumentTypeList>();

                return new PagedResult<DocumentTypeList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> DocumentTypeInsUpdtAsync(DocumentTypeInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.DocumentTypeInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<DocumentTypeDetail?> GetDocumentTypeDetailAsync(int DocTypeID)
        {
            var parameters = new
            {
                DocTypeID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<DocumentTypeDetail>(
                    StoredProcudures.Master.DocumentTypeDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteDocumentTypeAsync(int DocTypeID)
        {
            var parameters = new
            {
                DocTypeID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.DocumentTypeDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<DocumentCategoryList>> GetDocumentCategoryListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.DocumentCategoryList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<DocumentCategoryList>();

                return new PagedResult<DocumentCategoryList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> DocumentCategoryInsUpdtAsync(DocumentCategoryInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.DocumentCategoryInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<DocumentCategoryDetail?> GetDocumentCategoryDetailAsync(int CategoryID)
        {
            var parameters = new
            {
                CategoryID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<DocumentCategoryDetail>(
                    StoredProcudures.Master.DocumentCategoryDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteDocumentCategoryAsync(int CategoryID)
        {
            var parameters = new
            {
                CategoryID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.DocumentCategoryDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<DocumentSubCategoryListResult>> GetDocumentSubCategoryListAsync(DocumentSubCategoryListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                request.CategoryID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.DocumentSubCategoryList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<DocumentSubCategoryListResult>();

                return new PagedResult<DocumentSubCategoryListResult>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> DocumentSubCategoryInsUpdtAsync(DocumentSubCategoryInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.DocumentSubCategoryInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<DocumentSubCategoryDetail?> GetDocumentSubCategoryDetailAsync(int SubCatID)
        {
            var parameters = new
            {
                SubCatID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<DocumentSubCategoryDetail>(
                    StoredProcudures.Master.DocumentSubCategoryDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteDocumentSubCategoryAsync(int SubCatID)
        {
            var parameters = new
            {
                SubCatID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.DocumentSubCategoryDelete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<DocumentSubCategoryLevel2ListResult>> GetDocumentSubCategoryLevel2ListAsync(DocumentSubCategoryLevel2ListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                request.SubCatID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.DocumentSubCategoryLevel2List, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<DocumentSubCategoryLevel2ListResult>();

                return new PagedResult<DocumentSubCategoryLevel2ListResult>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> DocumentSubCategoryLevel2InsUpdtAsync(DocumentSubCategoryLevel2InsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.DocumentSubCategoryLevel2InsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<DocumentSubCategoryLevel2Detail?> GetDocumentSubCategoryLevel2DetailAsync(int SubCatID2)
        {
            var parameters = new
            {
                SubCatID2,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<DocumentSubCategoryLevel2Detail>(
                    StoredProcudures.Master.DocumentSubCategoryLevel2Detail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeleteDocumentSubCategoryLevel2Async(int SubCatID2)
        {
            var parameters = new
            {
                SubCatID2,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.DocumentSubCategoryLevel2Delete, parameters, commandType: CommandType.StoredProcedure);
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


        public async Task<PagedResult<PriorityList>> GetPriorityListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.PriorityList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<PriorityList>();

                return new PagedResult<PriorityList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items.AsList()
                };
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
        public async Task<int> PriorityInsUpdtAsync(PriorityInsUpdt request)
        {
            var parameters = new DynamicParameters(request);
            parameters.Add("TenantID", _currentUserService.GetTenantId(), DbType.Int32);
            parameters.Add("UserLoginID", _currentUserService.GetUserLoginId(), DbType.Int64);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<int>(
                    StoredProcudures.Master.PriorityInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<PriorityDetail?> GetPriorityDetailAsync(int PriorityID)
        {
            var parameters = new
            {
                PriorityID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<PriorityDetail>(
                    StoredProcudures.Master.PriorityDetail, parameters, commandType: CommandType.StoredProcedure);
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
        public async Task<bool> DeletePriorityAsync(int PriorityID)
        {
            var parameters = new
            {
                PriorityID,
                TenantID = _currentUserService.GetTenantId(),
                UserLoginID = _currentUserService.GetUserLoginId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                return await connection.QuerySingleAsync<bool>(
                    StoredProcudures.Master.PriorityDelete, parameters, commandType: CommandType.StoredProcedure);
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
