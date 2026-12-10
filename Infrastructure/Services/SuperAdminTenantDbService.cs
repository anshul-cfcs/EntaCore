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
using Microsoft.Extensions.Options;
using Microsoft.SqlServer.Server;
using System.ComponentModel.Design;
using System.Data;
using static System.Net.WebRequestMethods;

namespace Infrastructure.Services
{
    public class SuperAdminTenantDbService : ISuperAdminTenantDbService
    {

        private readonly IDapperConnectionFactory _connectionFactory;
        private readonly CoreDbContext _context;
        private readonly ITenantFolderService _TenantFolderService;
        private readonly IFileStorageService _fileStorageService;
        private readonly FileUploadOptions _fileUploadOptions;

        public SuperAdminTenantDbService(CoreDbContext context, IDapperConnectionFactory connectionFactory, ITenantFolderService TenantFolderService, IFileStorageService fileStorageService, IOptions<FileUploadOptions> fileUploadOptions)
        {
            _connectionFactory = connectionFactory;
            _context = context;
            _fileStorageService = fileStorageService;
            _TenantFolderService = TenantFolderService;
            _fileUploadOptions = fileUploadOptions.Value;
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
        public async Task<TenantDetailDto?> GetTenantDetailAsync(int TenantID)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<TenantDetailDto>(StoredProcudures.SuperAdmin.GetTenantDetail, new { TenantID }, commandType: CommandType.StoredProcedure);
        }
        public async Task<int> CreateTenantAsync(TenantInsUpdtRequest request, long LoginUserId)
        {
            request.Tenant.TenantCode = await GenerateTenantCodeAsync(request.Tenant.TenantName);

            _TenantFolderService.EnsureDefaultTenantFolders(request.Tenant.TenantCode);
            if (!string.IsNullOrWhiteSpace(request.Tenant.TenantLogo))
            {
                var logoFolderPath = _TenantFolderService.EnsureSubFolder(request.Tenant.TenantCode, TenantFolderNames.Logo);

                var fileName = await _fileStorageService.UploadBase64FileAsync(request.Tenant.TenantLogo, logoFolderPath, _fileUploadOptions.AllowedExtensions.ToArray(), _fileUploadOptions.MaxSizeMb);

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    request.Tenant.TenantLogo = _TenantFolderService.GetFileUrl(request.Tenant.TenantCode, TenantFolderNames.Logo, fileName);
                }
            }

            var parameters = new
            {
                request.TenantID,
                request.Tenant.TenantCode,
                request.Tenant.TenantName,
                request.Tenant.LegalName,
                request.Tenant.TenantLogo,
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

            using var connection = _connectionFactory.CreateConnection();
            var Tenantid=0;
            try
            {
                Tenantid = await connection.QuerySingleOrDefaultAsync<int>(StoredProcudures.SuperAdmin.TenantInsUpdt, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
            return Tenantid;
        }
        public async Task<int> UpdateTenantAsync(TenantInsUpdtRequest request, long LoginUserId)
        {
            if (!string.IsNullOrWhiteSpace(request.Tenant.TenantLogo))
            {
                var logoFolderPath = _TenantFolderService.EnsureSubFolder(request.Tenant.TenantCode, TenantFolderNames.Logo);

                var fileName = await _fileStorageService.UploadBase64FileAsync(request.Tenant.TenantLogo, logoFolderPath, _fileUploadOptions.AllowedExtensions.ToArray(), _fileUploadOptions.MaxSizeMb);

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    request.Tenant.TenantLogo = _TenantFolderService.GetFileUrl(request.Tenant.TenantCode, TenantFolderNames.Logo, fileName);
                }
            }

            var parameters = new
            {
                request.TenantID,
                request.Tenant.TenantCode,
                request.Tenant.TenantName,
                request.Tenant.LegalName,
                request.Tenant.TenantLogo,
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

            using var connection = _connectionFactory.CreateConnection();
            var Tenantid = 0;
            try
            {
                Tenantid = await connection.QuerySingleOrDefaultAsync<int>(StoredProcudures.SuperAdmin.TenantInsUpdt, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
            return Tenantid;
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
        public async Task<AdminDetailDto?> GetAdminDetailAsync(int adminID)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<AdminDetailDto>(StoredProcudures.SuperAdmin.AdminDetail, new { adminID }, commandType: CommandType.StoredProcedure);
        }
        public async Task<AdminInsUpdtResultDto> AdminInsUpdtAsync(AdminInsUpdtRequestDto request, long updatedByUserLoginId)
        {
            var parameters = new
            {
                TenantID = request.TenantId,
                EmailID = request.EmailId,
                request.UserID,
                request.UserName,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                LoginUserID = updatedByUserLoginId
            };
            using var connection = _connectionFactory.CreateConnection();
            try
            {
                return await connection.QuerySingleOrDefaultAsync<AdminInsUpdtResultDto>(StoredProcudures.SuperAdmin.AdminInsUpdt, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000 || ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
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
