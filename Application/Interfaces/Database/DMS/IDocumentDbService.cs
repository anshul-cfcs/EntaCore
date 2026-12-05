using Application.DTOs.DMS;
using Domain.CommonModels;

namespace Application.Interfaces.Database.DMS
{
    public interface IDocumentDbService
    {
        Task<PagedResult<DocumentListResult>> GetDocumentListAsync(DocumentListRequest request);
        Task<DocumentDetailResult?> GetDocumentDetailAsync(Guid DocumentID);
        Task<Guid> DocumentInsUpdtAsync(DocumentInsUpdtRequest request, IReadOnlyList<DocumentFileJson> files);
    }
}
