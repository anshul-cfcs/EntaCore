using Application.Interfaces.Database;
using Domain.CommonModels;

namespace Application.Services
{
    public class DropdownService
    {
        private readonly IDropdownDbService _dbService;

        public DropdownService(IDropdownDbService dbService)
        {
            _dbService = dbService;
        }

        public async Task<ResponseJson> GetInitialDropdownAsync(CancellationToken cancellationToken)
        {
            var result = await _dbService.GetInitialDropdownAsync(cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetEmployeeTypeDDLAsync(CancellationToken cancellationToken)
        {
            var result = await _dbService.GetEmployeeTypeDDLAsync(cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetPlantDDLAsync(int CompanyID, CancellationToken cancellationToken)
        {
            var result = await _dbService.GetPlantDDLAsync(CompanyID, cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetDocumentSubCategoryDDLAsync(int CategoryID, CancellationToken cancellationToken)
        {
            var result = await _dbService.GetDocumentSubCategoryDDLAsync(CategoryID, cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetDocumentSubCategoryLevel2DDLAsync(int SubCatID, CancellationToken cancellationToken)
        {
            var result = await _dbService.GetDocumentSubCategoryLevel2DDLAsync(SubCatID, cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetCoreCountryDDLAsync(CancellationToken cancellationToken)
        {
            var result = await _dbService.GetCoreCountryDDLAsync(cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetCoreStateDDLAsync(int countryId, CancellationToken cancellationToken)
        {
            var result = await _dbService.GetCoreStateDDLAsync(countryId, cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetCoreTimeZoneDDLAsync(CancellationToken cancellationToken)
        {
            var result = await _dbService.GetCoreTimeZoneDDLAsync(cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetCoreCurrencyDDLAsync(CancellationToken cancellationToken)
        {
            var result = await _dbService.GetCoreCurrencyDDLAsync(cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }

        public async Task<ResponseJson> GetCoreTenantDDLAsync(CancellationToken cancellationToken)
        {
            var result = await _dbService.GetCoreTenantDDLAsync(cancellationToken);
            return new ResponseJson(new Meta(1, "Success"), result);
        }
    }
}
