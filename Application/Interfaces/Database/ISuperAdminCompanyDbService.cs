using Application.DTOs;
using Domain.CommonModels;

namespace Application.Interfaces.Database
{
    public interface ISuperAdminCompanyDbService
    {
        //------------------------ Company ---------------------------- 
        Task<PagedResult<CompanyListDto>> GetCompanyListAsync(CompanyFilters filter);
        Task<CompanyDetailDto?> GetCompanyDetailAsync(int companyId);
        Task<int> CreateCompanyAsync(CompanyInsUpdtRequest request, long LoginUserId);
        Task<int> UpdateCompanyAsync(CompanyInsUpdtRequest request, long LoginUserId);

        //------------------------ Company Admin ---------------------------- 
        Task<AdminInsUpdtResultDto> AdminInsUpdtAsync(AdminInsUpdtRequestDto request, long updatedByUserLoginId);
        Task<PagedResult<AdminListDto>> GetAdminListAsync(AdminListFilterDto filter);
        Task<AdminDetailDto?> GetAdminDetailAsync(int adminID);
        //------------------------ Company Mail Configuration ---------------------------- 
        Task<Guid> MailConfigInsUpdtAsync(MailConfigInsUpdRequest request, long LoginUserId);
        Task<List<MailConfigListResultDto>> GetMailConfigListAsync(int companyId);
        Task<MailConfigDetailDto> GetMailConfigDetailAsnc(int mailConfigID);
    }
}
