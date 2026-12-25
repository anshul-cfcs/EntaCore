using Application.DTOs.DMS;
using Application.Interfaces;
using Application.Interfaces.Database.DMS;
using Application.Interfaces.DMS;
using Domain.CommonModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services.DMS
{
    public class WorkService : IWorkService
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IWorkDbService _workDbService;
        public WorkService(ICurrentUserService currentUserService, IWorkDbService workDbService)
        {
            _currentUserService = currentUserService;
            _workDbService = workDbService;
        }
        public Task<ResponseJson> GetWorkDetailAsync(Guid WorkID)
        {
            throw new NotImplementedException();
        }

        public Task<PagingMeta> GetWorkListAsync(WorkListRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseJson> WorkInsUpdtAsync(WorkInsUpdtRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
