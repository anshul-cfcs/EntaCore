using Application.DTOs.DMS;
using Application.Interfaces;
using Application.Interfaces.Database;
using Application.Interfaces.Database.DMS;
using Dapper;
using Domain.CommonModels;
using Domain.Exceptions;
using Infrastructure.Data;
using Infrastructure.Helpers;
using Infrastructure.Options;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Data;
using System.Text.Json;

namespace Infrastructure.Services.DMS
{
    public class DocumentDbService : IDocumentDbService
    {
        private readonly ITenantDapperConnectionFactory _connectionFactory;
        private readonly CoreDbContext _context;
        private readonly ITenantFolderService _TenantFolderService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileStorageService _fileStorageService;
        private readonly FileUploadOptions _fileUploadOptions;
        private readonly ILogger<DocumentDbService> _logger;

        public DocumentDbService(ITenantDapperConnectionFactory connectionFactory, CoreDbContext context,
            ITenantFolderService tenantFolderService, ICurrentUserService currentUserService,
            IFileStorageService fileStorageService, IOptions<FileUploadOptions> fileUploadOptions,
            ILogger<DocumentDbService> logger)
        {
            _connectionFactory = connectionFactory;
            _context = context;
            _TenantFolderService = tenantFolderService;
            _currentUserService = currentUserService;
            _fileStorageService = fileStorageService;
            _fileUploadOptions = fileUploadOptions.Value;
            _logger = logger;
        }
        public async Task<Guid> DocumentInsUpdtAsync(DocumentInsUpdtRequest request, IReadOnlyList<DocumentFileJson> files)
        {
            ArgumentNullException.ThrowIfNull(files);
            var tenantId = _currentUserService.GetTenantId();
            var tenantCode = await _context.TenantMasters
                .Where(tenant => tenant.TenantId == tenantId && tenant.IsActive && !tenant.IsDeleted)
                .Select(tenant => tenant.TenantCode)
                .SingleOrDefaultAsync();
            if (string.IsNullOrWhiteSpace(tenantCode))
                throw new AppException("Tenant access is unavailable.", 403);

            await using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.OpenAsync();

            _TenantFolderService.EnsureDefaultDMSFolders(tenantCode);
            var folderPath = _TenantFolderService.EnsureDMSSubFolder(tenantCode, DMSFolderNames.DocumentFile);
            var allowedExtensions = _fileUploadOptions.AllowedExtensions.ToArray();
            var uploadedPaths = new List<string>();
            var commitStarted = false;

            try
            {
                foreach (var item in files)
                {
                    var file = item?.File ?? throw new AppException("File details are required.");
                    if (string.IsNullOrWhiteSpace(file.FileBase64))
                        throw new AppException($"File content is required for '{file.OriginalFileName}'.");

                    file.FileName = await _fileStorageService.UploadBase64FileAsync(file.FileBase64, folderPath,
                        allowedExtensions, _fileUploadOptions.MaxSizeMb);
                    uploadedPaths.Add(Path.Combine(folderPath, file.FileName));
                    file.FileSize = _fileStorageService.GetFileSizeFromBase64(file.FileBase64);
                }

                var parameters = new DynamicParameters(new
                {
                    request.DocumentID,
                    request.DocumentName,
                    request.CompanyID,
                    request.PlantID,
                    request.DepartmentID,
                    request.CategoryID,
                    request.SubCatID,
                    request.SubCatID2,
                    DocumentValidUpto = request.DocumentValidUpto.ToDateTime(TimeOnly.MinValue),
                    request.Remark,
                    request.FileCount,
                    UserEmployeeID = _currentUserService.GetEmployeeId()
                });
                parameters.Add("DocumentJson", JsonSerializer.Serialize(files), DbType.AnsiString, size: -1);

                await using var transaction = await connection.BeginTransactionAsync();
                var documentId = await connection.QuerySingleOrDefaultAsync<Guid>(
                    StoredProcudures.Document.DocumentInsUpdt, parameters, transaction,
                    commandType: CommandType.StoredProcedure);
                if (documentId == Guid.Empty)
                    throw new AppException("The document could not be saved.", 500);

                commitStarted = true;
                await transaction.CommitAsync();
                return documentId;
            }
            catch (Exception ex)
            {
                if (commitStarted)
                {
                    // A lost commit acknowledgment can leave committed rows referring to these files.
                    _logger.LogWarning(ex, "Document save completion could not be confirmed for tenant {TenantId}.", tenantId);
                }
                else
                {
                    foreach (var path in uploadedPaths)
                    {
                        try
                        {
                            File.Delete(path);
                        }
                        catch (Exception cleanupError) when (cleanupError is IOException or UnauthorizedAccessException)
                        {
                            _logger.LogWarning(cleanupError, "Could not remove failed document upload {Path}.", path);
                        }
                    }
                }

                if (ex is SqlException { Number: 50000, State: 10 })
                    throw new AppException(ex.Message, statusCode: 401);

                throw;
            }
        }

        public async Task<DocumentDetailResult?> GetDocumentDetailAsync(Guid DocumentID)
        {
            using var connection = await _connectionFactory.CreateConnectionAsync();
            return await connection.QuerySingleOrDefaultAsync<DocumentDetailResult>(StoredProcudures.Document.DocumentDetail, new { DocumentID }, commandType: CommandType.StoredProcedure);
        }

        public async Task<PagedResult<DocumentListResult>> GetDocumentListAsync(DocumentListRequest request)
        {
            var parameters = new
            {
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                request.CategoryID,
                request.SubCategoryID,
                request.SubCategoryLevel2ID,
                request.CompanyID,
                request.PlantID,
                request.DepartmentID,
                request.DocUploadFrom,
                request.DocUploadUpto,
                request.DocValidUpto,
                request.StatusID,
                request.UploadByID,
                UserEmployeeID = _currentUserService.GetEmployeeId()
            };

            using var connection = await _connectionFactory.CreateConnectionAsync();
            try
            {
                using var results = await connection.QueryMultipleAsync(StoredProcudures.Document.DocumentList, parameters, commandType: CommandType.StoredProcedure);

                var totalCount = await results.ReadSingleAsync<int>();
                var documents = (await results.ReadAsync<DocumentListResult>()).ToList();

                return new PagedResult<DocumentListResult>
                {
                    TotalCount = totalCount,
                    NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                    Items = documents
                };
            }
            catch (SqlException ex) when (ex.Number == 50000 && ex.State == 10)
            {
                throw new AppException(ex.Message, statusCode: 401);
            }
        }
    }
}
