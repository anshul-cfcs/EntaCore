using Application.DTOs.DMS;
using Domain.CommonModels;

namespace Application.Interfaces.Database.DMS
{
    public interface IDocumentDbService
    {
        Task<PagedResult<DocumentListResult>> GetDocumentListAsync(DocumentListRequest request);
        Task<DocumentDetailResult?> GetDocumentDetailAsync(Guid DocumentID);
        Task<Guid> DocumentInsUpdtAsync(DocumentInsUpdtRequest request, IReadOnlyList<DocumentFileJson> files);

        Task<Guid> DocumentAccessLogUpdtAsync(DocumentAccessLogUpdtRequest request, string? ipAddress);
        Task<PagedResult<DocumentAccessLogListResult>> GetDocumentAccessLogListAsync(DocumentAccessLogListRequest request);

        Task<IReadOnlyList<DocumentUpdateLogListResult>> GetDocumentUpdateLogListAsync(Guid DocumentID);

        Task<PagedResult<ImprovementListResult>> GetImprovementListAsync(ImprovementListRequest request);
        Task<ImprovementDetailResult?> GetImprovementDetailAsync(Guid ImprovementID);
        Task<Guid> ImprovementInsUpdtAsync(ImprovementInsUpdtRequest request);
    }
}
