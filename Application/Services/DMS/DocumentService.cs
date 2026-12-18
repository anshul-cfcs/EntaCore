using Application.DTOs;
using Application.DTOs.DMS;
using Application.Interfaces;
using Application.Interfaces.Database.DMS;
using Application.Interfaces.DMS;
using Domain.CommonModels;
using Domain.Enums;
using Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Application.Services.DMS
{
    public class DocumentService : IDocumentService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IDocumentDbService _documentDbService;
        public DocumentService(ICurrentUserService currentUserService, IDocumentDbService documentDbService)
        {
            _currentUserService = currentUserService;
            _documentDbService = documentDbService;
        }
        public async Task<ResponseJson> DocumentInsUpdtAsync(DocumentInsUpdtRequest request, IReadOnlyList<DocumentFileJson> files)
        {
            ValidateInsUpdt(request, files);

            var createdByUserLoginId = _currentUserService.GetUserLoginId();
            if (createdByUserLoginId <= 0) throw new AppException("Invalid login user.");

            bool isCreate = request.DocumentID == Guid.Empty;
            var documentID = await _documentDbService.DocumentInsUpdtAsync(request, files);

            return new ResponseJson(new Meta(1, isCreate ? "Document added successfully" : "Document updated successfully"), new { DocumentID = documentID });
        }
        public async Task<ResponseJson> GetDocumentDetailAsync(Guid DocumentID)
        {
            var result = await _documentDbService.GetDocumentDetailAsync(DocumentID);

            if (result == null) throw new AppException("Document not found.");
            return new ResponseJson(new Meta(1, "Success"), result);
        }
        public async Task<PagingMeta> GetDocumentListAsync(DocumentListRequest request)
        {
            var UserLoginID = _currentUserService.GetUserLoginId();
            if (UserLoginID <= 0) throw new AppException("Invalid login user.");

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);

            var result = await _documentDbService.GetDocumentListAsync(request);

            return new PagingMeta(new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"), new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }

        public async Task<ResponseJson> DocumentAccessLogUpdtAsync(DocumentAccessLogUpdtRequest request, string? ipAddress)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (request.DocumentID == Guid.Empty || request.FileID == Guid.Empty)
                throw new AppException("DocumentID and FileID are required.");

            var accessLogId = await _documentDbService.DocumentAccessLogUpdtAsync(request, ipAddress);
            return new ResponseJson(new Meta(1, "Document access logged successfully"), new { AccessLogID = accessLogId });
        }

        public async Task<PagingMeta> GetDocumentAccessLogListAsync(DocumentAccessLogListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            // The procedure returns tenant-wide access history, including employee names and IP addresses.
            var role = (LoginType)_currentUserService.GetRoleId();
            if (role is not (LoginType.TenantAdmin or LoginType.SuperAdmin))
                throw new AppException("You are not authorized to view document access logs.", 403);

            var sortColumn = request.SortColumnName?.Trim().ToLowerInvariant();
            if (sortColumn is "doctypename" or "updatedat")
                throw new AppException("The access log procedure does not return the requested sort column.");

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);

            var result = await _documentDbService.GetDocumentAccessLogListAsync(request);
            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        public async Task<ResponseJson> GetDocumentUpdateLogListAsync(Guid DocumentID)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (DocumentID == Guid.Empty)
                throw new AppException("DocumentID is required.");

            var result = await _documentDbService.GetDocumentUpdateLogListAsync(DocumentID);
            if (result.Count == 0)
                throw new AppException("Update not found.", 404);

            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<PagingMeta> GetImprovementListAsync(ImprovementListRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            if (request.UploadFrom > request.UploadUpto)
                throw new AppException("UploadFrom must be on or before UploadUpto.");

            if (request.IsLock is not (0 or 1 or 2))
                throw new AppException("IsLock must be 0, 1, or 2.");

            (request.PageNo, request.PageSize) = ListPagination.Normalize(request.PageNo, request.PageSize);

            var result = await _documentDbService.GetImprovementListAsync(request);
            return new PagingMeta(
                new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"),
                new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }

        public async Task<ResponseJson> ImprovementInsUpdtAsync(ImprovementInsUpdtRequest request)
        {
            if (_currentUserService.GetUserLoginId() <= 0)
                throw new AppException("Invalid login user.", 401);

            request.ImprovementTitle = request.ImprovementTitle?.Trim() ?? string.Empty;
            if (request.ImprovementTitle.Length is 0 or > 1000)
                throw new AppException("Improvement title is required and must be at most 1000 characters.");

            if (request.Description?.Length > 2500)
                throw new AppException("Description must be at most 2500 characters.");

            if (request.CompanyID <= 0 || request.PlantID <= 0 || request.DepartmentID <= 0)
                throw new AppException("CompanyID, PlantID, and DepartmentID are required.");

            var isCreate = request.ImprovementID == Guid.Empty;
            var improvementId = await _documentDbService.ImprovementInsUpdtAsync(request);
            return new ResponseJson(
                new Meta(1, isCreate ? "Improvement added successfully" : "Improvement updated successfully"),
                new { ImprovementID = improvementId });
        }

        public async Task<ResponseJson> GetImprovementDetailAsync(Guid ImprovementID)
        {
            if (ImprovementID == Guid.Empty)
                throw new AppException("ImprovementID is required.");

            var result = await _documentDbService.GetImprovementDetailAsync(ImprovementID)
                ?? throw new AppException("Improvement not found.", 404);

            return new ResponseJson(new Meta(1, "Success"), result);
        }

        private static void ValidateInsUpdt(DocumentInsUpdtRequest request, IReadOnlyList<DocumentFileJson> files)
        {
            if (request.DocumentName == null) throw new AppException("DocumentName is required.");
            if (request.CompanyID == 0) throw new AppException("CompanyID is required.");
            if (request.PlantID == 0) throw new AppException("PlantID is required.");
            if (request.DepartmentID == 0) throw new AppException("Subscription information is required.");
            if (request.CategoryID == 0) throw new AppException("CategoryID is required.");
            if (request.DocumentValidUpto == default) throw new AppException("DocumentValidUpto is required.");
            if (files is null || files.Count == 0) throw new AppException("Master File is required.");
            if (request.FileCount != files.Count) throw new AppException("FileCount must match the number of files submitted.");
        }
    }
}
