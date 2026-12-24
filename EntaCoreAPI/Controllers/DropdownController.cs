using Application.Interfaces;
using Application.Interfaces.Database;
using Application.Services;
using Domain.CommonModels;
using Domain.Enums;
using Infrastructure.Data;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace EntaCoreAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/dropdown")]
    public class DropdownController : ControllerBase
    {
        private readonly DropdownService _service;

        public DropdownController(ITenantDapperConnectionFactory connectionFactory, CoreDbContext coreDbContext)
        {
            var dbService = new DropdownDbService(connectionFactory, coreDbContext);
            _service = new DropdownService(dbService);
        }

        [HttpGet("InitialDropdown")]
        public Task<ResponseJson> ddlInitial(CancellationToken cancellationToken)
            => _service.GetInitialDropdownAsync(cancellationToken);

        [HttpGet("EmployeeTypeDDL")]
        public Task<ResponseJson> ddlEmployeeType(CancellationToken cancellationToken)
            => _service.GetEmployeeTypeDDLAsync(cancellationToken);

        [HttpGet("PlantDDL/{CompanyID:int}")]
        public Task<ResponseJson> ddlPlant([Range(1, int.MaxValue)] int CompanyID, CancellationToken cancellationToken)
            => _service.GetPlantDDLAsync(CompanyID, cancellationToken);

        [HttpGet("DocumentSubCategoryDDL/{CategoryID:int}")]
        public Task<ResponseJson> ddlDocumentSubCategory([Range(1, int.MaxValue)] int CategoryID, CancellationToken cancellationToken)
            => _service.GetDocumentSubCategoryDDLAsync(CategoryID, cancellationToken);

        [HttpGet("DocumentSubCategoryLevel2DDL/{SubCatID:int}")]
        public Task<ResponseJson> ddlDocumentSubCategoryLevel2([Range(1, int.MaxValue)] int SubCatID, CancellationToken cancellationToken)
            => _service.GetDocumentSubCategoryLevel2DDLAsync(SubCatID, cancellationToken);

        [HttpGet("CountryDDL")]
        public Task<ResponseJson> GetCoreCountryDropdown(CancellationToken cancellationToken)
            => _service.GetCoreCountryDDLAsync(cancellationToken);

        [HttpGet("StateDDL/{countryId:int}")]
        public Task<ResponseJson> GetCoreStateDropdown([Range(1, int.MaxValue)] int countryId, CancellationToken cancellationToken)
            => _service.GetCoreStateDDLAsync(countryId, cancellationToken);

        [HttpGet("TimeZoneDDL")]
        public Task<ResponseJson> GetCoreTimeZoneDropdown(CancellationToken cancellationToken)
            => _service.GetCoreTimeZoneDDLAsync(cancellationToken);

        [HttpGet("CurrencyDDL")]
        public Task<ResponseJson> GetCoreCurrencyDropdown(CancellationToken cancellationToken)
            => _service.GetCoreCurrencyDDLAsync(cancellationToken);

        [HttpGet("TenantDDL")]
        public async Task<ActionResult<ResponseJson>> GetCoreTenantDropdown(
            [FromServices] ICurrentUserService currentUser, CancellationToken cancellationToken)
        {
            if (currentUser.GetRoleId() != (int)LoginType.SuperAdmin)
                return Forbid();

            return await _service.GetCoreTenantDDLAsync(cancellationToken);
        }
    }
}
