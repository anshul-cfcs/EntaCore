using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Dapper;
using Domain.CommonModels;
using Domain.Enums;
using Domain.Exceptions;
using Infrastructure.Data;
using Infrastructure.Helpers;
using Infrastructure.Options;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.SqlServer.Server;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Transactions;

namespace Infrastructure.Services
{
    public class SuperAdminTenantDbService : ISuperAdminTenantDbService
    {

        private readonly IDapperConnectionFactory _connectionFactory;
        private readonly ITenantDapperConnectionFactory _tenantConnectionFactory;
        private readonly CoreDbContext _context;
        private readonly ITenantFolderService _TenantFolderService;
        private readonly IFileStorageService _fileStorageService;
        private readonly FileUploadOptions _fileUploadOptions;
        private readonly ILogger<SuperAdminTenantDbService> _logger;

        public SuperAdminTenantDbService(CoreDbContext context, IDapperConnectionFactory connectionFactory, ITenantFolderService TenantFolderService, IFileStorageService fileStorageService, IOptions<FileUploadOptions> fileUploadOptions, ILogger<SuperAdminTenantDbService> logger, ITenantDapperConnectionFactory tenantConnectionFactory)
        {
            _connectionFactory = connectionFactory;
            _tenantConnectionFactory = tenantConnectionFactory;
            _context = context;
            _fileStorageService = fileStorageService;
            _TenantFolderService = TenantFolderService;
            _fileUploadOptions = fileUploadOptions.Value;
            _logger = logger;
        }
        //------------------------ Tenant ----------------------------------------------- 
        public async Task<PagedResult<TenantListDto>> GetTenantListAsync(TenantFilters filter)
        {
            var parameters = new
            {
                SearchString = filter.SearchString?.Trim() ?? string.Empty,
                filter.Active,
                filter.PageNo,
                filter.PageSize,
                SortColumn = filter.SortColumnName?.Trim() ?? string.Empty,
                filter.SortDirection
            };

            using var connection = _connectionFactory.CreateConnection();
            try
            {
                using var results = await connection.QueryMultipleAsync(StoredProcudures.SuperAdmin.GetTenantList, parameters, commandType: CommandType.StoredProcedure);

                var totalCount = await results.ReadSingleAsync<int>();
                var companies = (await results.ReadAsync<TenantListDto>()).ToList();

                return new PagedResult<TenantListDto>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)filter.PageNo * filter.PageSize < totalCount,
                    Items = companies
                };
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
        }
        public Task<bool> DeleteTenantAsync(int tenantId, long loginUserId) =>
            DeleteAsync(StoredProcudures.SuperAdmin.TenantDelete, new { TenantID = tenantId, LoginUserID = loginUserId });

        public Task<bool> DeleteAdminAsync(long userLoginId, long loginUserId) =>
            DeleteAsync(StoredProcudures.SuperAdmin.AdminDelete, new { UserLoginID = userLoginId, LoginUserID = loginUserId });

        public Task<bool> DeleteMailConfigAsync(Guid mailConfigurationId, long loginUserId) =>
            DeleteAsync(StoredProcudures.SuperAdmin.MailConfigDelete, new { MailConfigurationID = mailConfigurationId, LoginUserID = loginUserId });

        private async Task<bool> DeleteAsync(string procedure, object parameters)
        {
            using var connection = _connectionFactory.CreateConnection();
            try
            {
                return await connection.QuerySingleAsync<bool>(procedure, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000)
            {
                throw new AppException(ex.Message, ex.State == 10 ? 403 : 400);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new AppException("This record is in use and could not be deleted.", 409);
            }
            catch (SqlException ex) when (ex.Number == 2812)
            {
                throw new AppException("The delete operation is unavailable.", 503);
            }
        }

        public async Task<TenantDetailDto?> GetTenantDetailAsync(int TenantID)
        {
            using var connection = _connectionFactory.CreateConnection();
            var tenant = await connection.QuerySingleOrDefaultAsync<TenantDetailDto>(StoredProcudures.SuperAdmin.GetTenantDetail, new { TenantID }, commandType: CommandType.StoredProcedure);
            if (tenant is null)
                return null;

            return tenant;
        }
        public async Task<int> CreateTenantAsync(TenantInsUpdtRequest request, long LoginUserId)
        {
            var tenantCode = await GenerateTenantCodeAsync(request.Tenant.TenantName);
            _TenantFolderService.EnsureDefaultTenantFolders(tenantCode);

            return await SaveTenantAsync(request, tenantCode, LoginUserId);
        }

        public Task<int> UpdateTenantAsync(TenantInsUpdtRequest request, long LoginUserId)
            => SaveTenantAsync(request, request.Tenant.TenantCode, LoginUserId);

        private async Task<int> SaveTenantAsync(TenantInsUpdtRequest request, string? tenantCode, long LoginUserId)
        {
            string? uploadedLogoPath = null;
            var commitStarted = false;

            try
            {
                var tenantLogo = request.Tenant.TenantLogo;
                if (tenantLogo is null && request.TenantID > 0)
                {
                    var existingLogo = await _context.TenantMasters.AsNoTracking()
                        .Where(x => x.TenantId == request.TenantID)
                        .Select(x => x.TenantLogo)
                        .SingleOrDefaultAsync();
                    tenantLogo = Path.GetFileName(existingLogo);
                }
                else if (!string.IsNullOrWhiteSpace(tenantLogo))
                {
                    if (string.IsNullOrWhiteSpace(tenantCode))
                        throw new AppException("Tenant code is required.");

                    var folder = _TenantFolderService.EnsureSubFolder(tenantCode, TenantFolderNames.Logo);
                    var logoExtensions = _fileUploadOptions.AllowedExtensions
                        .Where(extension => extension.Equals("png", StringComparison.OrdinalIgnoreCase) || extension.Equals("jpg", StringComparison.OrdinalIgnoreCase))
                        .ToArray();
                    var fileName = await _fileStorageService.UploadBase64FileAsync(tenantLogo, folder, logoExtensions, _fileUploadOptions.MaxSizeMb, useGuidFileName: true);
                    uploadedLogoPath = Path.Combine(folder, fileName);
                    tenantLogo = fileName;
                }

                var parameters = new
                {
                    request.TenantID,
                    TenantCode = tenantCode,
                    request.Tenant.TenantName,
                    request.Tenant.LegalName,
                    TenantLogo = tenantLogo,
                    request.Tenant.SubTitle,
                    request.Tenant.RegistrationNo,
                    request.Tenant.Gstno,
                    request.Tenant.AddressLine1,
                    request.Tenant.AddressLine2,
                    request.Tenant.CityName,
                    request.Tenant.Pin,
                    request.Tenant.StateId,
                    request.Tenant.CountryId,
                    request.Tenant.Phone,
                    request.Tenant.Mobile,
                    request.Tenant.MailId,
                    request.Tenant.WebsiteUrl,
                    request.Tenant.PrimaryContactName,
                    request.Tenant.PrimaryContactPhone,
                    request.Tenant.PrimaryContactEmail,
                    request.Tenant.TimeZoneId,
                    request.Tenant.BaseUtcOffsetSec,
                    request.Tenant.CurrencyId,
                    request.Tenant.GracePeriodDays,
                    request.Tenant.MaxBranches,
                    request.Tenant.MaxUsers,
                    request.Tenant.IsTrial,
                    request.Tenant.TenantStatus,
                    request.Tenant.IsActive,
                    request.Tenant.TenantValidFrom,
                    request.Tenant.TenantValidUpto,
                    request.Tenant.FinancialYearStartMonth,
                    request.Tenant.IsDMS,
                    request.Tenant.IsCase,
                    request.Tenant.IsCompliance,
                    request.Tenant.IsTrading,
                    request.Tenant.IsBulkMail,
                    LoginUserId
                };

                await using var connection = (DbConnection)_connectionFactory.CreateConnection();
                await connection.OpenAsync();
                await using var transaction = await connection.BeginTransactionAsync();

                var tenantId = await connection.QuerySingleOrDefaultAsync<int>(
                    StoredProcudures.SuperAdmin.TenantInsUpdt, parameters, transaction, commandType: CommandType.StoredProcedure);
                if (tenantId <= 0)
                    throw new AppException("The tenant database did not confirm the save.", 500);

                commitStarted = true;
                await transaction.CommitAsync();
                return tenantId;
            }
            catch (Exception ex)
            {
                if (commitStarted)
                {
                    // The database might have committed before the connection reported a failure.
                    _logger.LogWarning(ex, "Tenant save completion could not be confirmed for tenant code {TenantCode}.", tenantCode);
                }
                else if (uploadedLogoPath is not null)
                {
                    try
                    {
                        File.Delete(uploadedLogoPath);
                    }
                    catch (Exception cleanupError) when (cleanupError is IOException or UnauthorizedAccessException)
                    {
                        _logger.LogWarning(cleanupError, "Could not remove failed tenant logo upload {Path}.", uploadedLogoPath);
                    }
                }

                if (ex is SqlException { Number: 50000, State: 10 })
                    throw new AppException(ex.Message, statusCode: 401);

                throw;
            }
        }

        private async Task<string> GenerateTenantCodeAsync(string TenantName)
        {
            var namePrefix = BuildTenantCodePrefix(TenantName);
            var prefix = new string(namePrefix.Where(c => c is (>= 'A' and <= 'Z') or (>= '0' and <= '9')).ToArray()).PadRight(4, 'X');

            using var connection = _connectionFactory.CreateConnection();
            var number = await connection.QuerySingleAsync<int>("SELECT NEXT VALUE FOR dbo.TenantCodeSequence;");

            return FormattableString.Invariant($"{prefix}C{number:D8}");
        }
        private static string BuildTenantCodePrefix(string TenantName)
        {
            if (string.IsNullOrWhiteSpace(TenantName)) throw new AppException("Tenant name is required.");

            var words = TenantName.ToUpper().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(CleanTenantWord).Where(x => !string.IsNullOrWhiteSpace(x)).Where(x => !TenantCodeIgnoreWords.Contains(x)).ToList();

            if (!words.Any()) throw new AppException("Valid Tenant name is required.");

            if (words.Count == 1)
            {
                return words[0].Length >= 4 ? words[0][..4] : words[0].PadRight(4, 'X');
            }

            if (words.Count == 2)
            {
                var firstPart = words[0].Length >= 3 ? words[0][..3] : words[0];

                return (firstPart + words[1][0]).PadRight(4, 'X');
            }

            var firstWordPart = words[0].Length >= 2 ? words[0][..2] : words[0].PadRight(2, 'X');

            return $"{firstWordPart}{words[1][0]}{words[2][0]}";
        }
        private static string CleanTenantWord(string word)
        {

            return new string(word.Where(char.IsLetterOrDigit).ToArray());
        }
        private static readonly HashSet<string> TenantCodeIgnoreWords = new(StringComparer.OrdinalIgnoreCase) { "AND", "THE", "OF", "FOR", "PVT", "PRIVATE", "LTD", "LIMITED", "LLP", "INC", "CORP", "Tenant", "CO" };


        //------------------------ Tenant Admin ----------------------------------------- 
        public async Task<PagedResult<AdminListDto>> GetAdminListAsync(AdminListFilterDto filter)
        {
            var parameters = new
            {
                SearchString = filter.SearchString?.Trim() ?? string.Empty,
                filter.Active,
                filter.PageNo,
                filter.PageSize,
                SortColumn = filter.SortColumnName?.Trim() ?? string.Empty,
                filter.SortDirection,
                TenantID = filter.TenantId,
                RoleID = (int)LoginType.TenantAdmin
            };

            using var connection = _connectionFactory.CreateConnection();
            try 
            {
                using var result = await connection.QueryMultipleAsync(StoredProcudures.SuperAdmin.AdminList, parameters, commandType: CommandType.StoredProcedure);

                var totalCount = await result.ReadSingleAsync<int>();
                var results = (await result.ReadAsync<AdminListDto>()).ToList();


                return new PagedResult<AdminListDto>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)filter.PageNo * filter.PageSize < totalCount,
                    Items = results
                };
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
        }
        public async Task<AdminDetailDto?> GetAdminDetailAsync(long adminID)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<AdminDetailDto>(StoredProcudures.SuperAdmin.AdminDetail, new { adminID }, commandType: CommandType.StoredProcedure);
        }
        public async Task<AdminInsUpdtResultDto> AdminInsUpdtAsync(AdminInsUpdtRequestDto request, long updatedByUserLoginId, Guid updatedByEmployeeId)
        {
            var parameters = new
            {
                TenantID = request.TenantId,
                EmailID = request.EmailId,
                request.UserName,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                LoginEmployeeID = updatedByEmployeeId
            };
            var centralParameters = new DynamicParameters(parameters);
            centralParameters.Add("UserID", request.UserID, DbType.Int64);
            centralParameters.Add("LoginUserID", updatedByUserLoginId, DbType.Int64);

            var tenantParameters = new DynamicParameters(parameters);

            await using var tenantConnection = await _tenantConnectionFactory.CreateConnectionForTenantAsync(request.TenantId);
            await using var connection = (DbConnection)_connectionFactory.CreateConnection();

            tenantConnection.ConnectionString = GetEnlistedConnectionString(tenantConnection.ConnectionString);
            connection.ConnectionString = GetEnlistedConnectionString(connection.ConnectionString);

            try
            {
                using var transaction = new TransactionScope(TransactionScopeOption.RequiresNew, new TransactionOptions
                {
                    IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                    Timeout = TransactionManager.DefaultTimeout
                }, TransactionScopeAsyncFlowOption.Enabled);

                await connection.OpenAsync();
                await tenantConnection.OpenAsync();

                var centralResult = await connection.QuerySingleOrDefaultAsync<AdminInsUpdtResultDto>(StoredProcudures.SuperAdmin.AdminInsUpdt, centralParameters, commandType: CommandType.StoredProcedure);
                if (centralResult is null || centralResult.EmployeeId == Guid.Empty || centralResult.UserLoginId <= 0)
                    throw new AppException("The central database did not confirm the tenant admin save.", 500);
                tenantParameters.Add("EmployeeID", centralResult.EmployeeId, DbType.Guid);
                tenantParameters.RemoveUnused = true;

                var tenantResult = await tenantConnection.QuerySingleOrDefaultAsync<AdminInsUpdtResultDto>(StoredProcudures.SuperAdmin.AdminInsUpdt, tenantParameters, commandType: CommandType.StoredProcedure);
                if (tenantResult is null || tenantResult.EmployeeId == Guid.Empty )
                    throw new AppException("The tenant database did not confirm the tenant admin save.", 500);

                transaction.Complete();
                return centralResult;
            }
            catch (SqlException ex) when (ex.Number == 50000 || ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }

            static string GetEnlistedConnectionString(string connectionString) =>
                new SqlConnectionStringBuilder(connectionString)
                {
                    Enlist = true,
                    TransactionBinding = "Explicit Unbind"
                }.ConnectionString;
        }


        //------------------------ Mail Configuration -------------------------------------
        public async Task<List<MailConfigListResultDto>> GetMailConfigListAsync(int TenantId)
        {
            var parameters = new
            {
                TenantID = TenantId
            };

            using var connection = _connectionFactory.CreateConnection();
            try
            {
                using var result = await connection.QueryMultipleAsync(StoredProcudures.SuperAdmin.MailConfigList, parameters, commandType: CommandType.StoredProcedure);

                var totalCount = await result.ReadSingleAsync<int>();
                var results = (await result.ReadAsync<MailConfigListResultDto>()).ToList();

                return results;
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
        }
        public async Task<MailConfigDetailDto?> GetMailConfigDetailAsync(Guid mailConfigID)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<MailConfigDetailDto>(StoredProcudures.SuperAdmin.MailConfigDetail, new { mailConfigID }, commandType: CommandType.StoredProcedure);
        }
        public async Task<Guid> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request, long LoginUserId)
        {
            var parameters = new
            {
                MailConfigurationID = request.MailConfigurationId,
                TenantID = request.TenantId,
                SenderMailID = request.SenderMailId,
                request.SenderPasswordHash,
                request.Smtpserver,
                request.Smtpport,
                request.SslMode,
                request.FromMailId,
                request.FromName,
                request.IsActive,
                LoginUserID = LoginUserId
            };
            using var connection = _connectionFactory.CreateConnection();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<Guid>(StoredProcudures.SuperAdmin.MailConfigInsUpdt, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
        }
    }
}
