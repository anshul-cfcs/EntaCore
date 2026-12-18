using Application.DTOs.DMS;
using Domain.CommonModels;
using Microsoft.AspNetCore.Mvc;

namespace Application.Interfaces.DMS
{
    public interface IDocumentService
    {
        //============================== Document ====================================
        Task<PagingMeta> GetDocumentListAsync(DocumentListRequest request);
        Task<ResponseJson> GetDocumentDetailAsync(Guid DocumentID);
        Task<ResponseJson> DocumentInsUpdtAsync(DocumentInsUpdtRequest request, IReadOnlyList<DocumentFileJson> files);

        Task<ResponseJson> DocumentAccessLogUpdtAsync(DocumentAccessLogUpdtRequest request, string? ipAddress);
        Task<PagingMeta> GetDocumentAccessLogListAsync(DocumentAccessLogListRequest request);

        Task<ResponseJson> GetDocumentUpdateLogListAsync(Guid DocumentID);

        Task<PagingMeta> GetImprovementListAsync(ImprovementListRequest request);
        Task<ResponseJson> GetImprovementDetailAsync(Guid ImprovementID);
        Task<ResponseJson> ImprovementInsUpdtAsync(ImprovementInsUpdtRequest request);
    }
}
