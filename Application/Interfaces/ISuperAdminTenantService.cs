using Application.DTOs;
using Domain.CommonModels;

namespace Application.Interfaces
{
    public interface ISuperAdminTenantService
    {
        //------------------------ Tenant ---------------------------- 
        Task<PagingMeta> GetTenantListAsync(TenantFilters filter);
        Task<ResponseJson> GetTenantDetailAsync(int TenantId);
        Task<ResponseJson> CreateTenantAsync(TenantInsUpdtRequest request);
        Task<ResponseJson> UpdateTenantAsync(TenantInsUpdtRequest request);

        //------------------------ Tenant Admin ---------------------------- 
        Task<ResponseJson> AdminInsUpdtAsync(AdminInsUpdtRequestDto request);
        Task<PagingMeta> AdminListAsync(AdminListFilterDto filter);
        Task<ResponseJson> AdminDetailAsync(long adminID);

        //------------------------ Mail Config ----------------------------
        Task<ResponseJson> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request);
        Task<ResponseJson> MailConfigListAsync(MailConfigListRequest filter);
        Task<ResponseJson> MailConfigDetailAsync(Guid mailConfigId);
        Task<ResponseJson> DeleteTenantAsync(int tenantId);
        Task<ResponseJson> DeleteAdminAsync(long userLoginId);
        Task<ResponseJson> DeleteMailConfigAsync(Guid mailConfigurationId);
    }
}
