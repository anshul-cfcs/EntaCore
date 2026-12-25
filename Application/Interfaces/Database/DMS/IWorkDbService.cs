using Application.DTOs.DMS;
using Domain.CommonModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Database.DMS
{
    public interface IWorkDbService
    {
        Task<PagedResult<WorkListResult>> GetWorkListAsync(WorkListRequest request);
        Task<WorkDetailResult?> GetWorkDetailAsync(Guid WorkID);
        Task<Guid> WorkInsUpdtAsync(WorkInsUpdtRequest request);
    }
}
