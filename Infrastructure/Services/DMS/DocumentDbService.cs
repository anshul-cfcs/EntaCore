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
        private const string DocumentAccessLogUpdtProcedure = "dbo.DocumentAccessLogUpdt";
        private const string DocumentAccessLogListProcedure = "dbo.DocumentAccessLogList";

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
                    FileCount = files.Count,
                    UserEmployeeID = _currentUserService.GetEmployeeId()
                });
                var fileMetadata = files.Select(item => new
                {
                    item.DocumentID,
                    File = new
                    {
                        item.File.FileID,
                        item.File.DocTypeID,
                        item.File.FileName,
                        item.File.OriginalFileName,
                        item.File.ValidUpto,
                        item.File.OrderNo,
                        item.File.FileSize
                    }
                });
                parameters.Add("DocumentJson", JsonSerializer.Serialize(fileMetadata), DbType.AnsiString, size: -1);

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
            await using var connection = await _connectionFactory.CreateConnectionAsync();
            using var results = await QueryDocumentDetailAsync(connection, DocumentID);

            var result = await results.ReadSingleOrDefaultAsync<DocumentDetailResult>();
            if (result is null)
                return null;

            result.Files = (await results.ReadAsync<DocumentFileDetailResult>()).AsList();
            return result;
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

        public async Task<Guid> DocumentAccessLogUpdtAsync(DocumentAccessLogUpdtRequest request, string? ipAddress)
        {
            var employeeId = _currentUserService.GetEmployeeId();
            if (employeeId == Guid.Empty)
                throw new AppException("Invalid employee identity.", 401);

            var parameters = new DynamicParameters(new
            {
                request.DocumentID,
                request.FileID,
                UserEmployeeID = employeeId
            });
            parameters.Add("IP", ipAddress, DbType.AnsiString, size: 200);

            await using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead);

            // The procedure looks up the file by FileID only. Verify the document and file pair first.
            const string fileLookup = """
                SELECT 1
                FROM dbo.DocumentFileMaster AS fileRow
                INNER JOIN dbo.DocumentMaster AS documentRow ON documentRow.DocumentID = fileRow.DocumentID
                WHERE fileRow.FileID = @FileID AND fileRow.DocumentID = @DocumentID;
                """;
            var fileExists = await connection.QuerySingleOrDefaultAsync<int>(
                fileLookup, new { request.DocumentID, request.FileID }, transaction);
            if (fileExists == 0)
                throw new AppException("The file was not found for this document.", 404);

            var accessLogId = await connection.QuerySingleOrDefaultAsync<Guid>(StoredProcudures.Document.DocumentAccessLogUpdt, parameters, transaction, commandType: CommandType.StoredProcedure);
            if (accessLogId == Guid.Empty)
                throw new AppException("The document access log could not be saved.", 500);

            await transaction.CommitAsync();
            return accessLogId;
        }

        public async Task<PagedResult<DocumentAccessLogListResult>> GetDocumentAccessLogListAsync(DocumentAccessLogListRequest request)
        {
            var employeeId = _currentUserService.GetEmployeeId();
            if (employeeId == Guid.Empty)
                throw new AppException("Invalid employee identity.", 401);

            var parameters = new
            {
                request.CompanyID,
                request.PlantID,
                request.DepartmentID,
                request.DocTypeID,
                request.CategoryID,  
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                UserEmployeeID = employeeId
            };

            await using var connection = await _connectionFactory.CreateConnectionAsync();
            using var results = await connection.QueryMultipleAsync(StoredProcudures.Document.DocumentAccessLogList, parameters, commandType: CommandType.StoredProcedure);
            var totalCount = await results.ReadSingleAsync<int>();
            var items = await results.ReadAsync<DocumentAccessLogListResult>();

            return new PagedResult<DocumentAccessLogListResult>
            {
                TotalCount = totalCount,
                NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                Items = items.AsList()
            };
        }
        public async Task<IReadOnlyList<DocumentUpdateLogListResult>> GetDocumentUpdateLogListAsync(Guid DocumentID)
        {
            await using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.OpenAsync();

            // Use the caller-aware document detail procedure before querying its history.
            using (var document = await QueryDocumentDetailAsync(connection, DocumentID))
            {
                if (await document.ReadSingleOrDefaultAsync<DocumentDetailResult>() is null)
                    throw new AppException("Document not found.", 404);
            }

            var history = await connection.QueryAsync<DocumentUpdateLogListResult>(
                StoredProcudures.Document.DocumentUpdateLogList, new { DocumentID }, commandType: CommandType.StoredProcedure);
            return history.AsList();
        }

        private Task<SqlMapper.GridReader> QueryDocumentDetailAsync(IDbConnection connection, Guid DocumentID)
        {
            var parameters = new { DocumentID, UserLoginID = _currentUserService.GetUserLoginId() };
            return connection.QueryMultipleAsync(StoredProcudures.Document.DocumentDetail, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<PagedResult<ImprovementListResult>> GetImprovementListAsync(ImprovementListRequest request)
        {
            var parameters = new DynamicParameters(new
            {
                request.CompanyID,
                request.PlantID,
                request.DepartmentID,
                request.UploadByID,
                request.IsLock,
                SearchString = request.SearchString?.Trim() ?? string.Empty,
                request.PageNo,
                request.PageSize,
                SortColumn = request.SortColumnName?.Trim() ?? string.Empty,
                request.SortDirection,
                UserLoginID = _currentUserService.GetUserLoginId()
            });
            parameters.Add("UploadFrom", request.UploadFrom.ToDateTime(TimeOnly.MinValue), DbType.Date);
            parameters.Add("UploadUpto", request.UploadUpto.ToDateTime(TimeOnly.MinValue), DbType.Date);

            await using var connection = await _connectionFactory.CreateConnectionAsync();
            using var results = await connection.QueryMultipleAsync(StoredProcudures.Document.ImprovementList,
                parameters, commandType: CommandType.StoredProcedure);
            var totalCount = await results.ReadSingleAsync<int>();
            var items = await results.ReadAsync<ImprovementListResult>();

            return new PagedResult<ImprovementListResult>
            {
                TotalCount = totalCount,
                NextPageAvailable = (long)request.PageNo * request.PageSize < totalCount,
                Items = items.AsList()
            };
        }

        public async Task<Guid> ImprovementInsUpdtAsync(ImprovementInsUpdtRequest request)
        {
            var employeeId = _currentUserService.GetEmployeeId();
            if (employeeId == Guid.Empty)
                throw new AppException("Invalid employee identity.", 401);

            var files = request.FileJson ?? throw new AppException("FileJson must be an array.");
            var uploadedPaths = new List<string>();
            var documentFiles = new List<object>(files.Count);
            var tenantId = _currentUserService.GetTenantId();
            var commitStarted = false;

            await using var connection = await _connectionFactory.CreateConnectionAsync();
            await connection.OpenAsync();

            try
            {
                if (files.Count > 0)
                {
                    var tenantCode = await _context.TenantMasters
                        .Where(tenant => tenant.TenantId == tenantId && tenant.IsActive && !tenant.IsDeleted)
                        .Select(tenant => tenant.TenantCode)
                        .SingleOrDefaultAsync();
                    if (string.IsNullOrWhiteSpace(tenantCode))
                        throw new AppException("Tenant access is unavailable.", 403);

                    var folderPath = _TenantFolderService.EnsureDMSSubFolder(tenantCode, DMSFolderNames.ImprovementFile);
                    var allowedExtensions = _fileUploadOptions.AllowedExtensions.ToArray();
                    foreach (var item in files)
                    {
                        var file = item?.File ?? throw new AppException("File details are required.");
                        if (file.DocTypeID <= 0 || string.IsNullOrWhiteSpace(file.OriginalFileName))
                            throw new AppException("DocTypeID and OriginalFileName are required for each file.");

                        if (string.IsNullOrWhiteSpace(file.FileBase64))
                            throw new AppException($"File content is required for '{file.OriginalFileName}'.");

                        var fileName = await _fileStorageService.UploadBase64FileAsync(file.FileBase64, folderPath,
                            allowedExtensions, _fileUploadOptions.MaxSizeMb);
                        uploadedPaths.Add(Path.Combine(folderPath, fileName));
                        documentFiles.Add(new
                        {
                            File = new { file.FileID, file.DocTypeID, FileName = fileName, file.OriginalFileName }
                        });
                    }
                }

                var parameters = new DynamicParameters(new
                {
                    request.ImprovementID,
                    request.ImprovementTitle,
                    request.CompanyID,
                    request.PlantID,
                    request.DepartmentID,
                    request.Description,
                    UserEmployeeID = employeeId
                });
                parameters.Add("DocumentJson", JsonSerializer.Serialize(documentFiles), DbType.AnsiString, size: -1);

                await using var transaction = await connection.BeginTransactionAsync();
                var improvementId = await connection.QuerySingleOrDefaultAsync<Guid>(
                    StoredProcudures.Document.ImprovementInsUpdt, parameters, transaction,
                    commandType: CommandType.StoredProcedure);
                if (improvementId == Guid.Empty)
                    throw new AppException("The improvement could not be saved.", 500);

                commitStarted = true;
                await transaction.CommitAsync();
                return improvementId;
            }
            catch (Exception ex)
            {
                if (commitStarted)
                {
                    _logger.LogWarning(ex, "Improvement save completion could not be confirmed for tenant {TenantId}.", tenantId);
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
                            _logger.LogWarning(cleanupError, "Could not remove failed improvement upload {Path}.", path);
                        }
                    }
                }

                if (ex is SqlException { Number: 51000 })
                    throw new AppException(ex.Message);

                throw;
            }
        }

        public async Task<ImprovementDetailResult?> GetImprovementDetailAsync(Guid ImprovementID)
        {
            var parameters = new { ImprovementID, UserLoginID = _currentUserService.GetUserLoginId() };
            await using var connection = await _connectionFactory.CreateConnectionAsync();
            using var results = await connection.QueryMultipleAsync(StoredProcudures.Document.ImprovementDetail,
                parameters, commandType: CommandType.StoredProcedure);

            var result = await results.ReadSingleOrDefaultAsync<ImprovementDetailResult>();
            if (result is null)
                return null;

            result.Files = (await results.ReadAsync<ImprovementFileDetailResult>()).AsList();
            return result;
        }
    }
}
