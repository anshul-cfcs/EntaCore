using Application.DTOs.DMS;
using Domain.CommonModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.DMS
{
    public interface IWorkService
    {
        Task<PagingMeta> GetWorkListAsync(WorkListRequest request);
        Task<ResponseJson> GetWorkDetailAsync(Guid WorkID);
        Task<ResponseJson> WorkInsUpdtAsync(WorkInsUpdtRequest request);
    }
}
