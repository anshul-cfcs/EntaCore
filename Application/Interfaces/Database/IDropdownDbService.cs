using Application.DTOs;

namespace Application.Interfaces.Database
{
    public interface IDropdownDbService
    {
        Task<InitialDropdownResult> GetInitialDropdownAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<EmployeeTypeDropdownItem>> GetEmployeeTypeDDLAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<PlantDropdownItem>> GetPlantDDLAsync(int CompanyID, CancellationToken cancellationToken);
        Task<IReadOnlyList<SubCatDropdownItem>> GetDocumentSubCategoryDDLAsync(int CategoryID, CancellationToken cancellationToken);
        Task<IReadOnlyList<SubCat2DropdownItem>> GetDocumentSubCategoryLevel2DDLAsync(int SubCatID, CancellationToken cancellationToken);
        Task<IReadOnlyList<CountryDropdownItem>> GetCoreCountryDDLAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<StateDropdownItem>> GetCoreStateDDLAsync(int countryId, CancellationToken cancellationToken);
        Task<IReadOnlyList<TimeZoneDropdownItem>> GetCoreTimeZoneDDLAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<TenantDropdownItem>> GetCoreTenantDDLAsync(CancellationToken cancellationToken);
        Task<IReadOnlyList<CurrencyDropdownItem>> GetCoreCurrencyDDLAsync(CancellationToken cancellationToken);
    }
}
