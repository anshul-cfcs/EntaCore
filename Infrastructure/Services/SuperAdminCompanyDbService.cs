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
    public class SuperAdminCompanyDbService : ISuperAdminCompanyDbService
    {

        private readonly IDapperConnectionFactory _connectionFactory;
        private readonly CoreDbContext _context;
        private readonly ICompanyFolderService _companyFolderService;
        private readonly IFileStorageService _fileStorageService;
        private readonly FileUploadOptions _fileUploadOptions;

        public SuperAdminCompanyDbService(CoreDbContext context, IDapperConnectionFactory connectionFactory, ICompanyFolderService companyFolderService, IFileStorageService fileStorageService, IOptions<FileUploadOptions> fileUploadOptions)
        {
            _connectionFactory = connectionFactory;
            _context = context;
            _fileStorageService = fileStorageService;
            _companyFolderService = companyFolderService;
            _fileUploadOptions = fileUploadOptions.Value;
        }
        //------------------------ Company ----------------------------------------------- 
        public async Task<PagedResult<CompanyListDto>> GetCompanyListAsync(CompanyFilters filter)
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
                using var results = await connection.QueryMultipleAsync(StoredProcudures.SuperAdmin.GetCompanyList, parameters, commandType: CommandType.StoredProcedure);

                var totalCount = await results.ReadSingleAsync<int>();
                var companies = (await results.ReadAsync<CompanyListDto>()).ToList();

                return new PagedResult<CompanyListDto>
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
        public async Task<CompanyDetailDto?> GetCompanyDetailAsync(int companyID)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<CompanyDetailDto>(StoredProcudures.SuperAdmin.GetCompanyDetail, new { companyID }, commandType: CommandType.StoredProcedure);
        }
        public async Task<int> CreateCompanyAsync(CompanyInsUpdtRequest request, long LoginUserId)
        {
            request.Company.CompanyCode = await GenerateCompanyCodeAsync(request.Company.CompanyName);

            _companyFolderService.EnsureDefaultCompanyFolders(request.Company.CompanyCode);
            if (!string.IsNullOrWhiteSpace(request.Company.CompanyLogo))
            {
                var logoFolderPath = _companyFolderService.EnsureSubFolder(request.Company.CompanyCode, CompanyFolderNames.Logo);

                var fileName = await _fileStorageService.UploadBase64FileAsync(request.Company.CompanyLogo, logoFolderPath, _fileUploadOptions.AllowedExtensions.ToArray(), _fileUploadOptions.MaxSizeMb);

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    request.Company.CompanyLogo = _companyFolderService.GetFileUrl(request.Company.CompanyCode, CompanyFolderNames.Logo, fileName);
                }
            }

            var parameters = new
            {
                request.CompanyID,
                request.Company.CompanyCode,
                request.Company.CompanyName,
                request.Company.LegalName,
                request.Company.CompanyLogo,
                request.Company.SubTitle,
                request.Company.RegistrationNo,
                request.Company.Gstno,
                request.Company.AddressLine1,
                request.Company.AddressLine2,
                request.Company.CityName,
                request.Company.Pin,
                request.Company.StateId,
                request.Company.CountryId,
                request.Company.Phone,
                request.Company.Mobile,
                request.Company.MailId,
                request.Company.WebsiteUrl,
                request.Company.PrimaryContactName,
                request.Company.PrimaryContactPhone,
                request.Company.PrimaryContactEmail,
                request.Company.TimeZoneId,
                request.Company.BaseUtcOffsetSec,
                request.Company.CurrencyId,
                request.Company.GracePeriodDays,
                request.Company.MaxBranches,
                request.Company.MaxUsers,
                request.Company.IsTrial,
                request.Company.CompanyStatus,
                request.Company.IsActive,
                request.Company.CompanyValidFrom,
                request.Company.CompanyValidUpto,
                request.Company.FinancialYearStartMonth,
                request.Company.IsDMS,
                request.Company.IsCase,
                request.Company.IsCompliance,
                request.Company.IsTrading,
                request.Company.IsBulkMail,
                LoginUserId
            };

            using var connection = _connectionFactory.CreateConnection();
            var companyid=0;
            try
            {
                companyid = await connection.QuerySingleOrDefaultAsync<int>(StoredProcudures.SuperAdmin.CompanyInsUpdt, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
            return companyid;
        }
        public async Task<int> UpdateCompanyAsync(CompanyInsUpdtRequest request, long LoginUserId)
        {
            if (!string.IsNullOrWhiteSpace(request.Company.CompanyLogo))
            {
                var logoFolderPath = _companyFolderService.EnsureSubFolder(request.Company.CompanyCode, CompanyFolderNames.Logo);

                var fileName = await _fileStorageService.UploadBase64FileAsync(request.Company.CompanyLogo, logoFolderPath, _fileUploadOptions.AllowedExtensions.ToArray(), _fileUploadOptions.MaxSizeMb);

                if (!string.IsNullOrWhiteSpace(fileName))
                {
                    request.Company.CompanyLogo = _companyFolderService.GetFileUrl(request.Company.CompanyCode, CompanyFolderNames.Logo, fileName);
                }
            }

            var parameters = new
            {
                request.CompanyID,
                request.Company.CompanyCode,
                request.Company.CompanyName,
                request.Company.LegalName,
                request.Company.CompanyLogo,
                request.Company.SubTitle,
                request.Company.RegistrationNo,
                request.Company.Gstno,
                request.Company.AddressLine1,
                request.Company.AddressLine2,
                request.Company.CityName,
                request.Company.Pin,
                request.Company.StateId,
                request.Company.CountryId,
                request.Company.Phone,
                request.Company.Mobile,
                request.Company.MailId,
                request.Company.WebsiteUrl,
                request.Company.PrimaryContactName,
                request.Company.PrimaryContactPhone,
                request.Company.PrimaryContactEmail,
                request.Company.TimeZoneId,
                request.Company.BaseUtcOffsetSec,
                request.Company.CurrencyId,
                request.Company.GracePeriodDays,
                request.Company.MaxBranches,
                request.Company.MaxUsers,
                request.Company.IsTrial,
                request.Company.CompanyStatus,
                request.Company.IsActive,
                request.Company.CompanyValidFrom,
                request.Company.CompanyValidUpto,
                request.Company.FinancialYearStartMonth,
                request.Company.IsDMS,
                request.Company.IsCase,
                request.Company.IsCompliance,
                request.Company.IsTrading,
                request.Company.IsBulkMail,
                LoginUserId
            };

            using var connection = _connectionFactory.CreateConnection();
            var companyid = 0;
            try
            {
                companyid = await connection.QuerySingleOrDefaultAsync<int>(StoredProcudures.SuperAdmin.CompanyInsUpdt, parameters, commandType: CommandType.StoredProcedure);
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
            return companyid;
        }
        private async Task<string> GenerateCompanyCodeAsync(string companyName)
        {
            var namePrefix = BuildCompanyCodePrefix(companyName);
            var prefix = new string(namePrefix.Where(c => c is (>= 'A' and <= 'Z') or (>= '0' and <= '9')).ToArray()).PadRight(4, 'X');

            using var connection = _connectionFactory.CreateConnection();
            var number = await connection.QuerySingleAsync<int>("SELECT NEXT VALUE FOR dbo.CompanyCodeSequence;");

            return FormattableString.Invariant($"{prefix}C{number:D8}");
        }
        private static string BuildCompanyCodePrefix(string companyName)
        {
            if (string.IsNullOrWhiteSpace(companyName)) throw new AppException("Company name is required.");

            var words = companyName.ToUpper().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(CleanCompanyWord).Where(x => !string.IsNullOrWhiteSpace(x)).Where(x => !CompanyCodeIgnoreWords.Contains(x)).ToList();

            if (!words.Any()) throw new AppException("Valid company name is required.");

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
        private static string CleanCompanyWord(string word)
        {

            return new string(word.Where(char.IsLetterOrDigit).ToArray());
        }
        private static readonly HashSet<string> CompanyCodeIgnoreWords = new(StringComparer.OrdinalIgnoreCase) { "AND", "THE", "OF", "FOR", "PVT", "PRIVATE", "LTD", "LIMITED", "LLP", "INC", "CORP", "COMPANY", "CO" };


        //------------------------ Company Admin ----------------------------------------- 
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
                CompanyID = filter.CompanyId,
                RoleID = (int)LoginType.CompanyAdmin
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
                CompanyID = request.CompanyId,
                EmailID = request.EmailId,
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
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
        }


        //------------------------ Mail Configuration -------------------------------------
        public async Task<List<MailConfigListResultDto>> GetMailConfigListAsync(int companyId)
        {
            var parameters = new
            {
                CompanyID = companyId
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
        public async Task<MailConfigDetailDto> GetMailConfigDetailAsnc(int mailConfigID)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QuerySingleOrDefaultAsync<MailConfigDetailDto>(StoredProcudures.SuperAdmin.MailConfigDetail, new { mailConfigID }, commandType: CommandType.StoredProcedure);
        }
        public async Task<Guid> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request, long LoginUserId)
        {
            var parameters = new
            {
                MailConfigurationID = request.MailConfigurationId,
                CompanyID = request.CompanyId,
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
