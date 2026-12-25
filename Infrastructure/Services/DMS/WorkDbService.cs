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
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.Json;

namespace Infrastructure.Services.DMS
{
    public class WorkDbService : IWorkDbService
    {
        private readonly ITenantDapperConnectionFactory _connectionFactory;
        private readonly ITenantFolderService _TenantFolderService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IFileStorageService _fileStorageService;
        private readonly FileUploadOptions _fileUploadOptions;
        private readonly ILogger<WorkDbService> _logger;

        public WorkDbService(ITenantDapperConnectionFactory connectionFactory,ITenantFolderService tenantFolderService, ICurrentUserService currentUserService, IFileStorageService fileStorageService, IOptions<FileUploadOptions> fileUploadOptions,ILogger<WorkDbService> logger)
        {
            _connectionFactory = connectionFactory;
            _TenantFolderService = tenantFolderService;
            _currentUserService = currentUserService;
            _fileStorageService = fileStorageService;
            _fileUploadOptions = fileUploadOptions.Value;
            _logger = logger;
        }
        public async Task<Guid> WorkInsUpdtAsync(WorkInsUpdtRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task<WorkDetailResult?> GetWorkDetailAsync(Guid WorkID)
        {
            throw new NotImplementedException();
        }

        public async Task<PagedResult<WorkListResult>> GetWorkListAsync(WorkListRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
