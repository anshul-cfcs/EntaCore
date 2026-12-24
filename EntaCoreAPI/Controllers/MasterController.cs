using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Application.Services;
using Azure.Core;
using Infrastructure.Services;
using Infrastructure.Options;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace EntaCoreAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/master")]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _service;

        public MasterController(ITenantDapperConnectionFactory connectionFactory, IDapperConnectionFactory coreConnectionFactory,
            ICurrentUserService currentUserService, ITenantFolderService tenantFolderService, IFileStorageService fileStorageService,
            IOptions<FileUploadOptions> fileUploadOptions, ILogger<MasterDbService> logger)
        {
            var dbService = new MasterDbService(connectionFactory, coreConnectionFactory, currentUserService,
                tenantFolderService, fileStorageService, fileUploadOptions, logger);
            _service = new MasterService(currentUserService, dbService);
        }

        [HttpPost("UserList")]
        public Task<IActionResult> UserList([FromBody] UserListRequest request) => ExecuteAsync(() => _service.GetUserListAsync(request));

        [HttpPost("UserInsUpdt")]
        public Task<IActionResult> UserInsUpdt([FromBody] UserInsUpdt request) => ExecuteAsync(() => _service.UserInsUpdtAsync(request));

        [HttpGet("UserDetail/{EmployeeID:Guid}")]
        public Task<IActionResult> UserDetail(Guid EmployeeID) => ExecuteAsync(() => _service.GetUserDetailAsync(EmployeeID));

        [HttpDelete("UserDelete/{EmployeeID:Guid}")]
        public Task<IActionResult> UserDelete(Guid EmployeeID) => ExecuteAsync(() => _service.DeleteUserAsync(EmployeeID));


        [HttpPost("CompanyList")]
        public Task<IActionResult> CompanyList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetCompanyListAsync(request));

        [HttpPost("CompanyInsUpdt")]
        public Task<IActionResult> CompanyInsUpdt([FromBody] CompanyInsUpdt request) => ExecuteAsync(() => _service.CompanyInsUpdtAsync(request));

        [HttpGet("CompanyDetail/{CompanyID:int}")]
        public Task<IActionResult> CompanyDetail(int CompanyID) => ExecuteAsync(() => _service.GetCompanyDetailAsync(CompanyID));

        [HttpDelete("CompanyDelete/{CompanyID:int}")]
        public Task<IActionResult> CompanyDelete(int CompanyID) => ExecuteAsync(() => _service.DeleteCompanyAsync(CompanyID));



        [HttpPost("PlantList")]
        public Task<IActionResult> PlantList([FromBody] PlantListRequest request) => ExecuteAsync(() => _service.GetPlantListAsync(request));

        [HttpPost("PlantInsUpdt")]
        public Task<IActionResult> PlantInsUpdt([FromBody] PlantInsUpdt request) => ExecuteAsync(() => _service.PlantInsUpdtAsync(request));

        [HttpDelete("PlantDelete/{PlantID:int}")]
        public Task<IActionResult> PlantDelete(int PlantID) => ExecuteAsync(() => _service.DeletePlantAsync(PlantID));



        [HttpPost("DepartmentList")]
        public Task<IActionResult> DepartmentList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDepartmentListAsync(request));

        [HttpPost("DepartmentInsUpdt")]
        public Task<IActionResult> DepartmentInsUpdt([FromBody] DepartmentInsUpdt request) => ExecuteAsync(() => _service.DepartmentInsUpdtAsync(request));

        [HttpDelete("DepartmentDelete/{DepartmentID:int}")]
        public Task<IActionResult> DepartmentDelete(int DepartmentID) => ExecuteAsync(() => _service.DeleteDepartmentAsync(DepartmentID));



        [HttpPost("DesignationList")]
        public Task<IActionResult> DesignationList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDesignationListAsync(request));

        [HttpPost("DesignationInsUpdt")]
        public Task<IActionResult> DesignationInsUpdt([FromBody] DesignationInsUpdt request) => ExecuteAsync(() => _service.DesignationInsUpdtAsync(request));

        [HttpDelete("DesignationDelete/{DesignationID:int}")]
        public Task<IActionResult> DesignationDelete(int DesignationID) => ExecuteAsync(() => _service.DeleteDesignationAsync(DesignationID));



        [HttpPost("DocumentTypeList")]
        public Task<IActionResult> DocumentTypeList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDocumentTypeListAsync(request));

        [HttpPost("DocumentTypeInsUpdt")]
        public Task<IActionResult> DocumentTypeInsUpdt([FromBody] DocumentTypeInsUpdt request) => ExecuteAsync(() => _service.DocumentTypeInsUpdtAsync(request));

        [HttpDelete("DocumentTypeDelete/{DocTypeID:int}")]
        public Task<IActionResult> DocumentTypeDelete(int DocTypeID) => ExecuteAsync(() => _service.DeleteDocumentTypeAsync(DocTypeID));



        [HttpPost("DocumentCategoryList")]
        public Task<IActionResult> DocumentCategoryList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDocumentCategoryListAsync(request));

        [HttpPost("DocumentCategoryInsUpdt")]
        public Task<IActionResult> DocumentCategoryInsUpdt([FromBody] DocumentCategoryInsUpdt request) => ExecuteAsync(() => _service.DocumentCategoryInsUpdtAsync(request));

        [HttpDelete("DocumentCategoryDelete/{CategoryID:int}")]
        public Task<IActionResult> DocumentCategoryDelete(int CategoryID) => ExecuteAsync(() => _service.DeleteDocumentCategoryAsync(CategoryID));



        [HttpPost("DocumentSubCategoryList")]
        public Task<IActionResult> DocumentSubCategoryList([FromBody] DocumentSubCategoryListRequest request) => ExecuteAsync(() => _service.GetDocumentSubCategoryListAsync(request));

        [HttpPost("DocumentSubCategoryInsUpdt")]
        public Task<IActionResult> DocumentSubCategoryInsUpdt([FromBody] DocumentSubCategoryInsUpdt request) => ExecuteAsync(() => _service.DocumentSubCategoryInsUpdtAsync(request));

        [HttpDelete("DocumentSubCategoryDelete/{SubCatID:int}")]
        public Task<IActionResult> DocumentSubCategoryDelete(int SubCatID) => ExecuteAsync(() => _service.DeleteDocumentSubCategoryAsync(SubCatID));



        [HttpPost("DocumentSubCategoryLevel2List")]
        public Task<IActionResult> DocumentSubCategoryLevel2List([FromBody] DocumentSubCategoryLevel2ListRequest request) => ExecuteAsync(() => _service.GetDocumentSubCategoryLevel2ListAsync(request));

        [HttpPost("DocumentSubCategoryLevel2InsUpdt")]
        public Task<IActionResult> DocumentSubCategoryLevel2InsUpdt([FromBody] DocumentSubCategoryLevel2InsUpdt request) => ExecuteAsync(() => _service.DocumentSubCategoryLevel2InsUpdtAsync(request));

        [HttpDelete("DocumentSubCategoryLevel2Delete/{SubCatID2:int}")]
        public Task<IActionResult> DocumentSubCategoryLevel2Delete(int SubCatID2) => ExecuteAsync(() => _service.DeleteDocumentSubCategoryLevel2Async(SubCatID2));



        [HttpPost("PriorityList")]
        public Task<IActionResult> PriorityList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetPriorityListAsync(request));

        [HttpPost("PriorityInsUpdt")]
        public Task<IActionResult> PriorityInsUpdt([FromBody] PriorityInsUpdt request) => ExecuteAsync(() => _service.PriorityInsUpdtAsync(request));

        [HttpDelete("PriorityDelete/{PriorityID:int}")]
        public Task<IActionResult> PriorityDelete(int PriorityID) => ExecuteAsync(() => _service.DeletePriorityAsync(PriorityID));


        private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action)
            => Ok(await action());
    }
}
