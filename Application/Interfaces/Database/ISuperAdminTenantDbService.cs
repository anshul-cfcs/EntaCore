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
        Task<AdminInsUpdtResultDto> AdminInsUpdtAsync(AdminInsUpdtRequestDto request, long updatedByUserLoginId, Guid updatedByEmployeeId);
        Task<PagedResult<AdminListDto>> GetAdminListAsync(AdminListFilterDto filter);
        Task<AdminDetailDto?> GetAdminDetailAsync(long adminID);
        //------------------------ Tenant Mail Configuration ---------------------------- 
        Task<Guid> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request, long LoginUserId);
        Task<List<MailConfigListResultDto>> GetMailConfigListAsync(int TenantId);
        Task<MailConfigDetailDto?> GetMailConfigDetailAsync(Guid mailConfigID);
        Task<bool> DeleteTenantAsync(int tenantId, long loginUserId);
        Task<bool> DeleteAdminAsync(long userLoginId, long loginUserId);
        Task<bool> DeleteMailConfigAsync(Guid mailConfigurationId, long loginUserId);
    }
}
