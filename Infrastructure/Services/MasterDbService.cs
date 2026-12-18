using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Dapper;
using Domain.CommonModels;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Helpers;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Transactions;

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

        public async Task<PagedResult<UserList>> GetUserListAsync(UserListRequest request)
        {
            var parameters = new
            {
                TenantID = _currentUserService.GetTenantId(),
                request.CompanyID,
                request.PlantID,
                request.RoleID,
                request.DepartmentID,
                request.ManagerID,
                request.SuperManagerID,
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.Active,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(
                    StoredProcudures.Master.UserList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = await results.ReadAsync<UserList>();

                return new PagedResult<UserList>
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
        public async Task<UserInsUpdtResult> UserInsUpdtAsync(UserInsUpdt request)
        {
            var tenantId = _currentUserService.GetTenantId();
            var userEmployeeId = _currentUserService.GetEmployeeId();
            if (userEmployeeId == Guid.Empty)
                throw new AppException("Invalid employee identity.", 401);

            var isCreate = request.EmployeeID == Guid.Empty;
            var employeeId = request.EmployeeID;
            var parameters = new DynamicParameters(new
            {
                request.EmployeeCode,
                TenantID = tenantId,
                request.CompanyID,
                request.ZoneID,
                request.RoleID,
                request.TitleName,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.PlantID,
                request.DepartmentID,
                request.DesignationID,
                request.EmploymentTypeId,
                request.CareOfTypeText,
                request.CareOfPersonName,
                request.TeamID,
                request.ManagerID,
                request.SubManagerID,
                request.SuperManagerID,
                request.GenderId,
                request.EmailID,
                request.ProfilePhoto,
                request.SignatureImage,
                request.PFNO,
                request.PanNo,
                request.AadharNo,
                request.Comments,
                request.IsActive,
                UserEmployeeID = userEmployeeId
            });
            parameters.Add("EmployeeID", employeeId, DbType.Guid);
            parameters.Add("JoiningDate", request.JoiningDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
            parameters.Add("Dob", request.Dob, DbType.DateTime);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var coreConnection = _coreConnectionFactory.CreateConnection();
            connection.ConnectionString = GetUserSaveConnectionString(connection.ConnectionString);
            coreConnection.ConnectionString = GetUserSaveConnectionString(coreConnection.ConnectionString);

            try
            {
                using var transaction = new TransactionScope(TransactionScopeOption.RequiresNew, new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    Timeout = TransactionManager.DefaultTimeout
                }, TransactionScopeAsyncFlowOption.Enabled);

                // Keep the tenant connection enlisted so the central connection joins before its first write.
                await connection.OpenAsync();
                var company = await connection.QuerySingleOrDefaultAsync<CompanyDetail>(StoredProcudures.Master.CompanyDetail, new { request.CompanyID, TenantID = tenantId, UserLoginID = _currentUserService.GetUserLoginId() }, commandType: CommandType.StoredProcedure);
                if (company is null)
                    throw new AppException("Company not found for this tenant.", 404);

                if (!isCreate)
                {
                    var tenantUser = await connection.QuerySingleOrDefaultAsync<UserDetail>(StoredProcudures.Master.UserDetail, new { EmployeeID = employeeId }, commandType: CommandType.StoredProcedure);

                    if (tenantUser?.TenantID != tenantId)
                        throw new AppException("User not found.", 404);

                    if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin && tenantUser.RoleID == (int)LoginType.SuperAdmin)
                        throw new AppException("You are not authorized to modify a super admin.", 403);
                }

                var coreParameters = new DynamicParameters(parameters);
                coreParameters.AddDynamicParams(new
                {
                    request.UserLoginID,
                    request.UserName,
                    request.IsTwoFactorAuth,
                    request.IsDMS,
                    request.IsCase,
                    request.IsCompliance,
                    request.IsTrading,
                    request.IsBulkMail,
                    request.IsAllowSMS,
                    request.IsAllowEmail,
                    request.LoginActive
                });

                var coreResult = await coreConnection.QuerySingleOrDefaultAsync<UserInsUpdtResult>(StoredProcudures.Master.UserInsUpdt, coreParameters, commandType: CommandType.StoredProcedure);

                if (coreResult is null || coreResult.IsSuccess == false || coreResult.EmployeeID == Guid.Empty || coreResult.UserLoginID <= 0 || (!isCreate && (coreResult.EmployeeID != employeeId || coreResult.UserLoginID != request.UserLoginID)))
                    throw new AppException(coreResult?.Message ?? "The central database did not save the user.", 500);

                parameters.Add("EmployeeID", coreResult.EmployeeID, DbType.Guid);
                var tenantEmployeeId = await connection.QuerySingleOrDefaultAsync<Guid>(StoredProcudures.Master.UserInsUpdt, parameters, commandType: CommandType.StoredProcedure);

                if (tenantEmployeeId != coreResult.EmployeeID)
                    throw new AppException("The tenant database did not confirm the user save.", 500);

                transaction.Complete();
                return coreResult;
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new AppException(ex.Message, ex.State == 10 ? 401 : 400);
            }
            catch (SqlException ex) when (ex.Number is 50003 or 50004 or 2601 or 2627)
            {
                throw new AppException("A master record with the same key already exists.", 409);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new AppException("The operation conflicts with related master data.", 409);
            }
            catch (SqlException ex) when (ex.Number is 50005 or 50006)
            {
                throw new AppException(ex.Message, 404);
            }
            catch (SqlException ex) when (ex.Number is 50001 or 50002)
            {
                throw new AppException(ex.Message);
            }
        }

        private static string GetUserSaveConnectionString(string connectionString) =>
            new SqlConnectionStringBuilder(connectionString)
            {
                Enlist = true,
                TransactionBinding = "Explicit Unbind"
            }.ConnectionString;

        public async Task<UserDetail?> GetUserDetailAsync(Guid EmployeeID)
        {
            var parameters = new
            {
                EmployeeID
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                var result = await connection.QuerySingleOrDefaultAsync<UserDetail>(StoredProcudures.Master.UserDetail, parameters, commandType: CommandType.StoredProcedure);
                return result?.TenantID == _currentUserService.GetTenantId() ? result : null;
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
        public async Task<bool> DeleteUserAsync(Guid EmployeeID)
        {
            var userEmployeeId = _currentUserService.GetEmployeeId();
            if (userEmployeeId == Guid.Empty)
                throw new AppException("Invalid employee identity.", 401);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                var tenantUser = await connection.QuerySingleOrDefaultAsync<UserDetail>(StoredProcudures.Master.UserDetail, new { EmployeeID }, commandType: CommandType.StoredProcedure);
                if (tenantUser?.TenantID != _currentUserService.GetTenantId())
                    return false;

                if (_currentUserService.GetRoleId() != (int)LoginType.SuperAdmin && tenantUser.RoleID == (int)LoginType.SuperAdmin)
                    throw new AppException("You are not authorized to delete a super admin.", 403);

                await connection.ExecuteAsync(StoredProcudures.Master.UserDelete, new { EmployeeID, UserEmployeeID = userEmployeeId }, commandType: CommandType.StoredProcedure);
                return true;
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new AppException(ex.Message, ex.State == 10 ? 401 : 400);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new AppException("The operation conflicts with related master data.", 409);
            }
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.CompanyList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.CompanyInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<CompanyDetail>(StoredProcudures.Master.CompanyDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.CompanyDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.PlantList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.PlantInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<PlantDetail>(StoredProcudures.Master.PlantDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.PlantDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DepartmentList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.DepartmentInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<DepartmentDetail>(StoredProcudures.Master.DepartmentDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.DepartmentDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DesignationList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.DesignationInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<DesignationDetail>(StoredProcudures.Master.DesignationDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.DesignationDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentTypeList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.DocumentTypeInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<DocumentTypeDetail>(StoredProcudures.Master.DocumentTypeDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.DocumentTypeDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentCategoryList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.DocumentCategoryInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<DocumentCategoryDetail>(StoredProcudures.Master.DocumentCategoryDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.DocumentCategoryDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentSubCategoryList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.DocumentSubCategoryInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<DocumentSubCategoryDetail>(StoredProcudures.Master.DocumentSubCategoryDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.DocumentSubCategoryDelete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentSubCategoryLevel2List, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.DocumentSubCategoryLevel2InsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<DocumentSubCategoryLevel2Detail>(StoredProcudures.Master.DocumentSubCategoryLevel2Detail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.DocumentSubCategoryLevel2Delete, parameters, commandType: CommandType.StoredProcedure);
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.PriorityList, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<int>(StoredProcudures.Master.PriorityInsUpdt, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleOrDefaultAsync<PriorityDetail>(StoredProcudures.Master.PriorityDetail, parameters, commandType: CommandType.StoredProcedure);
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
                return await connection.QuerySingleAsync<bool>(StoredProcudures.Master.PriorityDelete, parameters, commandType: CommandType.StoredProcedure);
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
