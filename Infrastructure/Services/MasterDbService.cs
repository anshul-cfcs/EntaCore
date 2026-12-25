using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Dapper;
using Domain.CommonModels;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Helpers;
using Infrastructure.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Data;
using System.Transactions;

namespace Infrastructure.Services
{
    public class MasterDbService : IMasterDbService
    {
        private readonly ITenantDapperConnectionFactory _connectionFactory;
        private readonly IDapperConnectionFactory _coreConnectionFactory;
        private readonly ICurrentUserService _currentUserService;
        private readonly ITenantFolderService _tenantFolderService;
        private readonly IFileStorageService _fileStorageService;
        private readonly FileUploadOptions _fileUploadOptions;
        private readonly ILogger<MasterDbService> _logger;

        public MasterDbService(ITenantDapperConnectionFactory connectionFactory, IDapperConnectionFactory coreConnectionFactory, ICurrentUserService currentUserService, ITenantFolderService tenantFolderService, IFileStorageService fileStorageService, IOptions<FileUploadOptions> fileUploadOptions, ILogger<MasterDbService> logger)
        {
            _connectionFactory = connectionFactory;
            _coreConnectionFactory = coreConnectionFactory;
            _currentUserService = currentUserService;
            _fileStorageService = fileStorageService;
            _tenantFolderService = tenantFolderService;
            _fileUploadOptions = fileUploadOptions.Value;
            _logger = logger;
        }

        public async Task<PagedResult<UserList>> GetUserListAsync(UserListRequest request)
        {
            var parameters = new
            {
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.UserList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = (await results.ReadAsync<UserList>()).AsList();

                foreach (var item in items)
                {
                    item.ProfilePhotoPath = GetImagePath(item.ProfilePhoto, TenantFolderNames.Employee);
                }

                return new PagedResult<UserList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items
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
            var loginEmployeeId = _currentUserService.GetEmployeeId();
            if (loginEmployeeId == Guid.Empty)
                throw new AppException("Invalid employee identity.", 401);

            var employeeId = request.EmployeeID;
            var isCreate = employeeId == Guid.Empty;
            string? imageFolder = null;
            string[]? imageExtensions = null;
            var uploadedImages = new List<string>(2);
            var commitRequested = false;

            var parameters = new DynamicParameters(new
            {
                request.EmployeeCode,
                request.RoleID,
                request.TitleName,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.CompanyID,
                request.ZoneID,
                request.PlantID,
                request.DepartmentID,
                request.DesignationID,
                request.EmpTypeId,
                request.CareOfTypeText,
                request.CareOfPersonName,
                request.TeamID,
                request.ManagerID,
                request.SubManagerID,
                request.SuperManagerID,
                request.GenderId,
                request.EmailID,
                request.Mobile,
                request.PFNO,
                request.PanNo,
                request.AadharNo,
                request.Comments,
                LoginEmployeeID = loginEmployeeId
            });
            parameters.Add("EmployeeID", employeeId, DbType.Guid);
            parameters.Add("JoiningDate", request.JoiningDate?.ToDateTime(TimeOnly.MinValue), DbType.Date);
            parameters.Add("Dob", request.Dob?.ToDateTime(TimeOnly.MinValue), DbType.Date);

            using var connection = await _connectionFactory.CreateConnectionAsync();
            using var coreConnection = _coreConnectionFactory.CreateConnection();
            connection.ConnectionString = GetUserSaveConnectionString(connection.ConnectionString);
            coreConnection.ConnectionString = GetUserSaveConnectionString(coreConnection.ConnectionString);

            try
            {
                UserInsUpdtResult coreResult;
                (string? ProfilePhoto, string? SignatureImage) existingImages = default;
                string? profilePhoto;
                string? signatureImage;

                using (var transaction = new TransactionScope(TransactionScopeOption.RequiresNew, new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    Timeout = TransactionManager.DefaultTimeout
                }, TransactionScopeAsyncFlowOption.Enabled))
                {
                    await connection.OpenAsync();

                    if (!isCreate)
                    {
                        const string imageQuery = """SELECT ProfilePhoto, SignatureImage FROM dbo.EmployeeMaster WHERE EmployeeID = @EmployeeID;""";
                        existingImages = await coreConnection.QuerySingleOrDefaultAsync<(string?, string?)>(imageQuery, new { EmployeeID = employeeId });
                    }

                    profilePhoto = await PrepareImageAsync(request.ProfilePhoto, existingImages.ProfilePhoto);
                    signatureImage = await PrepareImageAsync(request.SignatureImage, existingImages.SignatureImage);
                    parameters.Add("ProfilePhoto", profilePhoto);
                    parameters.Add("SignatureImage", signatureImage);

                    var coreParameters = new DynamicParameters(parameters);
                    coreParameters.AddDynamicParams(new
                    {
                        request.UserLoginID,
                        request.UserName,
                        TenantID = tenantId,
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

                    coreResult = await coreConnection.QuerySingleOrDefaultAsync<UserInsUpdtResult>(StoredProcudures.Master.UserInsUpdt, coreParameters, commandType: CommandType.StoredProcedure)
                        ?? throw new AppException("The central database did not save the user.", 500);

                    if (coreResult.IsSuccess == false || coreResult.EmployeeID == Guid.Empty || coreResult.UserLoginID <= 0 || (!isCreate && (coreResult.EmployeeID != employeeId || coreResult.UserLoginID != request.UserLoginID)))
                        throw new AppException(coreResult.Message ?? "The central database did not save the user.", 500);

                    parameters.Add("EmployeeID", coreResult.EmployeeID, DbType.Guid);
                    var tenantEmployeeId = await connection.QuerySingleOrDefaultAsync<Guid>(StoredProcudures.Master.UserInsUpdt, parameters, commandType: CommandType.StoredProcedure);

                    if (tenantEmployeeId != coreResult.EmployeeID)
                        throw new AppException("The tenant database did not confirm the user save.", 500);

                    transaction.Complete();
                    commitRequested = true;
                }

                foreach (var previous in new[] { existingImages.ProfilePhoto, existingImages.SignatureImage })
                {
                    if (!string.Equals(previous, profilePhoto, StringComparison.OrdinalIgnoreCase) && !string.Equals(previous, signatureImage, StringComparison.OrdinalIgnoreCase))
                        DeleteImage(previous);
                }

                return coreResult;
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new AppException(ex.Message, ex.State == 10 ? 401 : 400);
            }
            catch (SqlException ex) when (ex.Number is 50003 or 50004)
            {
                throw new AppException(ex.Message, 409);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                throw new AppException("A user with the same unique value already exists.", 409, ex);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new AppException("The user could not be saved because a database constraint was violated.", 409, ex);
            }
            catch (SqlException ex) when (ex.Number is 50005 or 50006)
            {
                throw new AppException(ex.Message, 404);
            }
            catch (SqlException ex) when (ex.Number is 50001 or 50002)
            {
                throw new AppException(ex.Message);
            }
            catch (TransactionAbortedException)
            {
                commitRequested = false;
                throw;
            }
            finally
            {
                if (!commitRequested)
                {
                    foreach (var fileName in uploadedImages)
                        DeleteImage(fileName);
                }
            }

            async Task<string?> PrepareImageAsync(string? submitted, string? current)
            {
                if (string.IsNullOrWhiteSpace(submitted) || string.Equals(submitted.Trim(), current, StringComparison.Ordinal))
                    return current;

                imageFolder ??= _tenantFolderService.EnsureSubFolder(_currentUserService.GetTenantCode(), TenantFolderNames.Employee);
                imageExtensions ??= _fileUploadOptions.AllowedExtensions.Where(extension => extension.Equals("png", StringComparison.OrdinalIgnoreCase) || extension.Equals("jpg", StringComparison.OrdinalIgnoreCase)).ToArray();

                var fileName = await _fileStorageService.UploadBase64FileAsync(submitted.Trim(), imageFolder, imageExtensions, _fileUploadOptions.MaxSizeMb, useGuidFileName: true);
                uploadedImages.Add(fileName);
                return fileName;
            }

            void DeleteImage(string? fileName)
            {
                if (imageFolder is null || string.IsNullOrEmpty(fileName) || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || !Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _))
                    return;

                try
                {
                    File.Delete(Path.Combine(imageFolder, fileName));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    _logger.LogWarning(ex, "Could not clean up employee image {FileName}.", fileName);
                }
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
            using var coreConnection = _coreConnectionFactory.CreateConnection();
            try
            {
                var coreResult = await coreConnection.QuerySingleOrDefaultAsync(StoredProcudures.Master.UserDetail, parameters, commandType: CommandType.StoredProcedure);
                var tenantResult = await connection.QuerySingleOrDefaultAsync(StoredProcudures.Master.UserDetail, parameters, commandType: CommandType.StoredProcedure);
                if (coreResult is not null && tenantResult is not null)
                {
                    UserDetail Detail = new UserDetail();

                    Detail.EmployeeID = coreResult.EmployeeID;
                    Detail.UserLoginID = coreResult.UserLoginID;
                    Detail.EmployeeCode = coreResult?.EmployeeCode;
                    Detail.UserName = coreResult?.UserName;
                    Detail.RoleID = coreResult?.RoleID;
                    Detail.RoleName = coreResult?.RoleName;
                    Detail.IsTwoFactorAuth = coreResult?.IsTwoFactorAuth;
                    Detail.IsDMS = coreResult?.IsDMS;
                    Detail.IsCase = coreResult?.IsCase;
                    Detail.IsCompliance = coreResult?.IsCompliance;
                    Detail.IsTrading = coreResult?.IsTrading;
                    Detail.IsBulkMail = coreResult?.IsBulkMail;
                    Detail.IsAllowEmail = coreResult?.IsAllowEmail;
                    Detail.IsAllowSMS = coreResult?.IsAllowSMS;
                    Detail.LoginActive = coreResult?.LoginActive;

                    Detail.TitleName = tenantResult?.TitleName;
                    Detail.FirstName = tenantResult?.FirstName;
                    Detail.MiddleName = tenantResult?.MiddleName;
                    Detail.LastName = tenantResult?.LastName;
                    Detail.FullName = tenantResult?.FullName;
                    Detail.CompanyID = tenantResult?.CompanyID;
                    Detail.CompanyName = tenantResult?.CompanyName;
                    Detail.PlantID = tenantResult?.PlantID;
                    Detail.PlantName = tenantResult?.PlantName;
                    Detail.ZoneID = tenantResult?.ZoneID;
                    Detail.ZoneName = tenantResult?.ZoneName;
                    Detail.DepartmentID = tenantResult?.DepartmentID;
                    Detail.DepartmentName = tenantResult?.DepartmentName;
                    Detail.DesignationID = tenantResult?.DesignationID;
                    Detail.DesignationName = tenantResult?.DesignationName;
                    Detail.CareOfTypeText = tenantResult?.CareOfTypeText;
                    Detail.CareOfPersonName = tenantResult?.CareOfPersonName;
                    Detail.TeamID = tenantResult?.TeamID;
                    Detail.EmpTypeID = tenantResult?.EmpTypeID;
                    Detail.EmpTypeName = tenantResult?.EmpTypeName;
                    Detail.ManagerID = tenantResult?.ManagerID;
                    Detail.ManagerName = tenantResult?.ManagerName;
                    Detail.SuperManagerID = tenantResult?.SuperManagerID;
                    Detail.SuperManagerName = tenantResult?.SuperManagerName;
                    Detail.SubManagerID = tenantResult?.SubManagerID;
                    Detail.SubManagerName = tenantResult?.SubManagerName;
                    Detail.GenderID = tenantResult?.GenderID;
                    Detail.GenderName = tenantResult?.GenderName;
                    Detail.EmailID = tenantResult?.EmailID;
                    Detail.Mobile = tenantResult?.Mobile;
                    Detail.IsActive = tenantResult?.IsActive;
                    Detail.StatusName = tenantResult?.StatusName;
                    Detail.JoiningDate = tenantResult?.JoiningDate is DateTime joiningDate ? DateOnly.FromDateTime(joiningDate) : null;
                    Detail.ProfilePhoto = tenantResult?.ProfilePhoto;
                    Detail.ProfilePhotoPath = GetImagePath(tenantResult?.ProfilePhoto, TenantFolderNames.Employee);
                    Detail.SignatureImage = tenantResult?.SignatureImage;
                    Detail.SignatureImagePath = GetImagePath(tenantResult?.SignatureImage, TenantFolderNames.Employee);
                    Detail.PFNO = tenantResult?.PFNO;
                    Detail.Dob = tenantResult?.Dob is DateTime dob ? DateOnly.FromDateTime(dob) : null;
                    Detail.PanNo = tenantResult?.PanNo;
                    Detail.AadharNo = tenantResult?.AadharNo;
                    Detail.IsExited = tenantResult?.IsExited;
                    Detail.ExitedText = tenantResult?.ExitedText;
                    Detail.ExitDate = tenantResult?.ExitDate is DateTime exitDate ? DateOnly.FromDateTime(exitDate) : null;
                    Detail.Comments = tenantResult?.Comments;
                    Detail.CreatedBy = tenantResult?.CreatedBy;
                    Detail.CreatedByName = tenantResult?.CreatedByName;
                    Detail.CreatedAt = tenantResult?.CreatedAt;
                    Detail.UpdatedBy = tenantResult?.UpdatedBy;
                    Detail.UpdatedByName = tenantResult?.UpdatedByName;
                    Detail.UpdatedAt = tenantResult?.UpdatedAt;

                    return Detail;
                }
                else
                {
                    return null;
                }
                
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


        private string GetImagePath(string? imageName, string FolderName)
        {
            if (string.IsNullOrWhiteSpace(imageName) || imageName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                return string.Empty;

            return _tenantFolderService.GetFileUrl(_currentUserService.GetTenantCode(), FolderName, imageName);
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
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.CompanyList, parameters, commandType: CommandType.StoredProcedure);
                var totalCount = await results.ReadSingleAsync<int>();
                var items = (await results.ReadAsync<CompanyList>()).AsList();

                foreach (var item in items)
                {
                    item.CompanyLogoPath = GetImagePath(item.CompanyLogo, TenantFolderNames.Logo);
                }

                return new PagedResult<CompanyList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items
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
            string? imageFolder = null;
            string? uploadedImage = null;
            string? existingImage = null;
            var tenantCode = _currentUserService.GetTenantCode();
            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                if (!string.IsNullOrEmpty(request.CompanyLogo))
                {
                    imageFolder = _tenantFolderService.EnsureSubFolder(tenantCode, TenantFolderNames.Logo);
                    var imageExtensions = _fileUploadOptions.AllowedExtensions.Where(extension => extension.Equals("png", StringComparison.OrdinalIgnoreCase) || extension.Equals("jpg", StringComparison.OrdinalIgnoreCase)).ToArray();

                    uploadedImage = await _fileStorageService.UploadBase64FileAsync(request.CompanyLogo.Trim(), imageFolder, imageExtensions, _fileUploadOptions.MaxSizeMb, useGuidFileName: true);
                }
                var parameters = new DynamicParameters(request);
                parameters.Add("CompanyLogo", uploadedImage, DbType.String);
                parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

                if (request.CompanyID > 0 && uploadedImage is not null)
                {
                    const string imageQuery = """SELECT CompanyLogo FROM dbo.CompanyMaster WHERE CompanyID = @CompanyID;""";
                    existingImage = await connection.QuerySingleOrDefaultAsync<string?>(imageQuery, new { request.CompanyID });
                }

                var result = await connection.QuerySingleAsync<int>(StoredProcudures.Master.CompanyInsUpdt, parameters, commandType: CommandType.StoredProcedure);
                if (request.CompanyID > 0 && !string.IsNullOrEmpty(request.CompanyLogo))
                {
                    DeleteImage(result > 0 ? existingImage : uploadedImage);
                }
                return result;
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                DeleteImage(uploadedImage);
                throw new AppException(ex.Message, ex.State == 10 ? 401 : 400);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                DeleteImage(uploadedImage);
                throw new AppException("A master record with the same key already exists.", 409);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                DeleteImage(uploadedImage);
                throw new AppException("The operation conflicts with related master data.", 409);
            }

            void DeleteImage(string? fileName)
            {
                if (imageFolder is null || string.IsNullOrEmpty(fileName) || fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || !Guid.TryParse(Path.GetFileNameWithoutExtension(fileName), out _))
                    return;

                try
                {
                    File.Delete(Path.Combine(imageFolder, fileName));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    _logger.LogWarning(ex, "Could not clean up logo image {FileName}.", fileName);
                }
            }
        }
        public async Task<CompanyDetail?> GetCompanyDetailAsync(int CompanyID)
        {
            var parameters = new
            {
                CompanyID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                var company = await connection.QuerySingleOrDefaultAsync<CompanyDetail>(StoredProcudures.Master.CompanyDetail, parameters, commandType: CommandType.StoredProcedure);
                if (company is not null) company.CompanyLogoPath = GetImagePath(company.CompanyLogo, TenantFolderNames.Logo);
                return company;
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
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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
            parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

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
        public async Task<bool> DeletePlantAsync(int PlantID)
        {
            var parameters = new
            {
                PlantID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                List<DepartmentList> items;
                int totalCount;
                using (var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DepartmentList, parameters, commandType: CommandType.StoredProcedure))
                {
                    totalCount = await results.ReadSingleAsync<int>();
                    items = (await results.ReadAsync<DepartmentList>()).AsList();
                }
                return new PagedResult<DepartmentList>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items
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
            parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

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
        public async Task<bool> DeleteDepartmentAsync(int DepartmentID)
        {
            var parameters = new
            {
                DepartmentID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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


        public async Task<IReadOnlyList<DesignationList>> GetDesignationListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DesignationList, parameters, commandType: CommandType.StoredProcedure);

                var items = await results.ReadAsync<DesignationList>();

                return items.AsList();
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
            parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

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
        public async Task<bool> DeleteDesignationAsync(int DesignationID)
        {
            var parameters = new
            {
                DesignationID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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


        public async Task<IReadOnlyList<DocumentTypeList>> GetDocumentTypeListAsync(MasterListRequest request)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                List<DocumentTypeList> items;
                using (var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentTypeList, commandType: CommandType.StoredProcedure))
                {
                    items = (await results.ReadAsync<DocumentTypeList>()).AsList();
                }

                return items;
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
        public async Task<bool> DeleteDocumentTypeAsync(int DocTypeID)
        {
            var parameters = new
            {
                DocTypeID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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


        public async Task<IReadOnlyList<DocumentCategoryList>> GetDocumentCategoryListAsync(MasterListRequest request)
        {
            var parameters = new
            {
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                List<DocumentCategoryList> items;
                using (var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentCategoryList, parameters, commandType: CommandType.StoredProcedure))
                {
                    items = (await results.ReadAsync<DocumentCategoryList>()).AsList();
                }
                return items;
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
            parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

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
        public async Task<bool> DeleteDocumentCategoryAsync(int CategoryID)
        {
            var parameters = new
            {
                CategoryID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                List<DocumentSubCategoryListResult> items;
                int totalCount;
                using (var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentSubCategoryList, parameters, commandType: CommandType.StoredProcedure))
                {
                    totalCount = await results.ReadSingleAsync<int>();
                    items = (await results.ReadAsync<DocumentSubCategoryListResult>()).AsList();
                }

                return new PagedResult<DocumentSubCategoryListResult>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items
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
            parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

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
        public async Task<bool> DeleteDocumentSubCategoryAsync(int SubCatID)
        {
            var parameters = new
            {
                SubCatID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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
                request.CategoryID,
                request.SubCatID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                List<DocumentSubCategoryLevel2ListResult> items;
                int totalCount;
                using (var results = await connection.QueryMultipleAsync(StoredProcudures.Master.DocumentSubCategoryLevel2List, parameters, commandType: CommandType.StoredProcedure))
                {
                    totalCount = await results.ReadSingleAsync<int>();
                    items = (await results.ReadAsync<DocumentSubCategoryLevel2ListResult>()).AsList();
                }

                return new PagedResult<DocumentSubCategoryLevel2ListResult>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = items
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
            parameters.Add("LoginEmployeeID", _currentUserService.GetEmployeeId(), DbType.Guid);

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
        public async Task<bool> DeleteDocumentSubCategoryLevel2Async(int SubCatID2)
        {
            var parameters = new
            {
                SubCatID2,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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


        public async Task<IReadOnlyList<PriorityList>> GetPriorityListAsync(MasterListRequest request)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                List<PriorityList> items;
                using (var results = await connection.QueryMultipleAsync(StoredProcudures.Master.PriorityList, commandType: CommandType.StoredProcedure))
                {
                    items = (await results.ReadAsync<PriorityList>()).AsList();
                }

                return items;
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
        public async Task<bool> DeletePriorityAsync(int PriorityID)
        {
            var parameters = new
            {
                PriorityID,
                LoginEmployeeID = _currentUserService.GetEmployeeId()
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
