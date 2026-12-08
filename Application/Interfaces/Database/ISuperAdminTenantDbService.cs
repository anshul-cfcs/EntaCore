using Application.DTOs;
using Domain.CommonModels;

namespace Application.Interfaces.Database
{
    public interface ISuperAdminTenantDbService
    {
        //------------------------ Tenant ---------------------------- 
        Task<PagedResult<TenantListDto>> GetTenantListAsync(TenantFilters filter);
        Task<TenantDetailDto?> GetTenantDetailAsync(int TenantId);
        Task<int> CreateTenantAsync(TenantInsUpdtRequest request, long LoginUserId);
        Task<int> UpdateTenantAsync(TenantInsUpdtRequest request, long LoginUserId);

        //------------------------ Tenant Admin ---------------------------- 
        Task<AdminInsUpdtResultDto> AdminInsUpdtAsync(AdminInsUpdtRequestDto request, long updatedByUserLoginId);
        Task<PagedResult<AdminListDto>> GetAdminListAsync(AdminListFilterDto filter);
        Task<AdminDetailDto?> GetAdminDetailAsync(int adminID);
        //------------------------ Tenant Mail Configuration ---------------------------- 
        Task<Guid> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request, long LoginUserId);
        Task<List<MailConfigListResultDto>> GetMailConfigListAsync(int TenantId);
        Task<MailConfigDetailDto?> GetMailConfigDetailAsync(Guid mailConfigID);
    }
}
