using Application.DTOs;
using Application.DTOs.DMS;
using Application.Interfaces;
using Application.Interfaces.Database.DMS;
using Application.Interfaces.DMS;
using Domain.CommonModels;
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
            ValidateInsUpdt(request);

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

            request.PageNo = Math.Max(request.PageNo, 1);
            request.PageSize = request.PageSize > 0 ? request.PageSize : 10;

            var result = await _documentDbService.GetDocumentListAsync(request);

            return new PagingMeta(new Meta(1, result.Items.Count > 0 ? "Success" : "Data Not Found"), new data(request.PageNo, result.TotalCount, result.NextPageAvailable, result.Items));
        }
        private static void ValidateInsUpdt(DocumentInsUpdtRequest request)
        {
            if (request.DocumentName == null) throw new AppException("DocumentName is required.");
            if (request.CompanyID == 0) throw new AppException("CompanyID is required.");
            if (request.PlantID == 0) throw new AppException("PlantID is required.");
            if (request.DepartmentID == 0) throw new AppException("Subscription information is required.");
            if (request.CategoryID == 0) throw new AppException("CategoryID is required.");
            if (request.DocumentValidUpto == default) throw new AppException("DocumentValidUpto is required.");
            if (request.FileCount == 0) throw new AppException("Master File is required.");
        }
    }
}
