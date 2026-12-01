using Application.DTOs;
using Domain.CommonModels;

namespace Application.Interfaces
{
    public interface ISuperAdminCompanyService
    {
        //------------------------ Company ---------------------------- 
        Task<PagingMeta> GetCompanyListAsync(CompanyFilters filter);
        Task<ResponseJson> GetCompanyDetailAsync(int companyId);
        Task<ResponseJson> CreateCompanyAsync(CompanyInsUpdtRequest request);
        Task<ResponseJson> UpdateCompanyAsync(CompanyInsUpdtRequest request);

        //------------------------ Company Admin ---------------------------- 
        Task<ResponseJson> AdminInsUpdtAsync(AdminInsUpdtRequestDto request);
        Task<PagingMeta> AdminListAsync(AdminListFilterDto filter);
        Task<ResponseJson> AdminDetailAsync(int companyID);

        //------------------------ Mail Config ----------------------------
        Task<ResponseJson> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request);
        Task<ResponseJson> MailConfigListAsync(MailConfigListRequest filter);
        Task<ResponseJson> MailConfigDetailAsync(int mailConfigId);
    }
}
