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
    }
}
