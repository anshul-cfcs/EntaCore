using Application.DTOs;
using Application.Interfaces;
using Application.Interfaces.Database;
using Application.Services;
using Azure.Core;
using Domain.Exceptions;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EntaCoreAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/master")]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _service;

        public MasterController(ITenantDapperConnectionFactory connectionFactory, IDapperConnectionFactory coreConnectionFactory, ICurrentUserService currentUserService)
        {
            var dbService = new MasterDbService(connectionFactory, coreConnectionFactory, currentUserService);
            _service = new MasterService(currentUserService, dbService);
        }

        [HttpPost("UserList")]
        public Task<IActionResult> UserList([FromBody] UserList request)
        {
            try
            {
                return Ok(await _service.GetUserListAsync(request));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpPost("UserInsUpdt")]
        public Task<IActionResult> UserInsUpdt([FromBody] UserInsUpdt request)
        {
            try
            {
                return Ok(await _service.UserInsUpdtAsync(request));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("UserDetail/{EmployeeID:Guid}")]
        public Task<IActionResult> UserDetail(Guid EmployeeID)
        {
            try
            {
                return Ok(await _service.GetUserDetailAsync(EmployeeID));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpDelete("UserDelete/{EmployeeID:Guid}")]
        public Task<IActionResult> UserDelete(Guid EmployeeID)
        {
            try
            {
                return Ok(await _service.DeleteUserAsync(EmployeeID));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        } 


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

        [HttpGet("PlantDetail/{PlantID:int}")]
        public Task<IActionResult> PlantDetail(int PlantID) => ExecuteAsync(() => _service.GetPlantDetailAsync(PlantID));

        [HttpDelete("PlantDelete/{PlantID:int}")]
        public Task<IActionResult> PlantDelete(int PlantID) => ExecuteAsync(() => _service.DeletePlantAsync(PlantID));



        [HttpPost("DepartmentList")]
        public Task<IActionResult> DepartmentList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDepartmentListAsync(request));

        [HttpPost("DepartmentInsUpdt")]
        public Task<IActionResult> DepartmentInsUpdt([FromBody] DepartmentInsUpdt request) => ExecuteAsync(() => _service.DepartmentInsUpdtAsync(request));

        [HttpGet("DepartmentDetail/{DepartmentID:int}")]
        public Task<IActionResult> DepartmentDetail(int DepartmentID) => ExecuteAsync(() => _service.GetDepartmentDetailAsync(DepartmentID));

        [HttpDelete("DepartmentDelete/{DepartmentID:int}")]
        public Task<IActionResult> DepartmentDelete(int DepartmentID) => ExecuteAsync(() => _service.DeleteDepartmentAsync(DepartmentID));



        [HttpPost("DesignationList")]
        public Task<IActionResult> DesignationList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDesignationListAsync(request));

        [HttpPost("DesignationInsUpdt")]
        public Task<IActionResult> DesignationInsUpdt([FromBody] DesignationInsUpdt request) => ExecuteAsync(() => _service.DesignationInsUpdtAsync(request));

        [HttpGet("DesignationDetail/{DesignationID:int}")]
        public Task<IActionResult> DesignationDetail(int DesignationID) => ExecuteAsync(() => _service.GetDesignationDetailAsync(DesignationID));

        [HttpDelete("DesignationDelete/{DesignationID:int}")]
        public Task<IActionResult> DesignationDelete(int DesignationID) => ExecuteAsync(() => _service.DeleteDesignationAsync(DesignationID));



        [HttpPost("DocumentTypeList")]
        public Task<IActionResult> DocumentTypeList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDocumentTypeListAsync(request));

        [HttpPost("DocumentTypeInsUpdt")]
        public Task<IActionResult> DocumentTypeInsUpdt([FromBody] DocumentTypeInsUpdt request) => ExecuteAsync(() => _service.DocumentTypeInsUpdtAsync(request));

        [HttpGet("DocumentTypeDetail/{DocTypeID:int}")]
        public Task<IActionResult> DocumentTypeDetail(int DocTypeID) => ExecuteAsync(() => _service.GetDocumentTypeDetailAsync(DocTypeID));

        [HttpDelete("DocumentTypeDelete/{DocTypeID:int}")]
        public Task<IActionResult> DocumentTypeDelete(int DocTypeID) => ExecuteAsync(() => _service.DeleteDocumentTypeAsync(DocTypeID));



        [HttpPost("DocumentCategoryList")]
        public Task<IActionResult> DocumentCategoryList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetDocumentCategoryListAsync(request));

        [HttpPost("DocumentCategoryInsUpdt")]
        public Task<IActionResult> DocumentCategoryInsUpdt([FromBody] DocumentCategoryInsUpdt request) => ExecuteAsync(() => _service.DocumentCategoryInsUpdtAsync(request));

        [HttpGet("DocumentCategoryDetail/{CategoryID:int}")]
        public Task<IActionResult> DocumentCategoryDetail(int CategoryID) => ExecuteAsync(() => _service.GetDocumentCategoryDetailAsync(CategoryID));

        [HttpDelete("DocumentCategoryDelete/{CategoryID:int}")]
        public Task<IActionResult> DocumentCategoryDelete(int CategoryID) => ExecuteAsync(() => _service.DeleteDocumentCategoryAsync(CategoryID));



        [HttpPost("DocumentSubCategoryList")]
        public Task<IActionResult> DocumentSubCategoryList([FromBody] DocumentSubCategoryListRequest request) => ExecuteAsync(() => _service.GetDocumentSubCategoryListAsync(request));

        [HttpPost("DocumentSubCategoryInsUpdt")]
        public Task<IActionResult> DocumentSubCategoryInsUpdt([FromBody] DocumentSubCategoryInsUpdt request) => ExecuteAsync(() => _service.DocumentSubCategoryInsUpdtAsync(request));

        [HttpGet("DocumentSubCategoryDetail/{SubCatID:int}")]
        public Task<IActionResult> DocumentSubCategoryDetail(int SubCatID) => ExecuteAsync(() => _service.GetDocumentSubCategoryDetailAsync(SubCatID));

        [HttpDelete("DocumentSubCategoryDelete/{SubCatID:int}")]
        public Task<IActionResult> DocumentSubCategoryDelete(int SubCatID) => ExecuteAsync(() => _service.DeleteDocumentSubCategoryAsync(SubCatID));



        [HttpPost("DocumentSubCategoryLevel2List")]
        public Task<IActionResult> DocumentSubCategoryLevel2List([FromBody] DocumentSubCategoryLevel2ListRequest request) => ExecuteAsync(() => _service.GetDocumentSubCategoryLevel2ListAsync(request));

        [HttpPost("DocumentSubCategoryLevel2InsUpdt")]
        public Task<IActionResult> DocumentSubCategoryLevel2InsUpdt([FromBody] DocumentSubCategoryLevel2InsUpdt request) => ExecuteAsync(() => _service.DocumentSubCategoryLevel2InsUpdtAsync(request));

        [HttpGet("DocumentSubCategoryLevel2Detail/{SubCatID2:int}")]
        public Task<IActionResult> DocumentSubCategoryLevel2Detail(int SubCatID2) => ExecuteAsync(() => _service.GetDocumentSubCategoryLevel2DetailAsync(SubCatID2));

        [HttpDelete("DocumentSubCategoryLevel2Delete/{SubCatID2:int}")]
        public Task<IActionResult> DocumentSubCategoryLevel2Delete(int SubCatID2) => ExecuteAsync(() => _service.DeleteDocumentSubCategoryLevel2Async(SubCatID2));



        [HttpPost("PriorityList")]
        public Task<IActionResult> PriorityList([FromBody] MasterListRequest request) => ExecuteAsync(() => _service.GetPriorityListAsync(request));

        [HttpPost("PriorityInsUpdt")]
        public Task<IActionResult> PriorityInsUpdt([FromBody] PriorityInsUpdt request) => ExecuteAsync(() => _service.PriorityInsUpdtAsync(request));

        [HttpGet("PriorityDetail/{PriorityID:int}")]
        public Task<IActionResult> PriorityDetail(int PriorityID) => ExecuteAsync(() => _service.GetPriorityDetailAsync(PriorityID));

        [HttpDelete("PriorityDelete/{PriorityID:int}")]
        public Task<IActionResult> PriorityDelete(int PriorityID) => ExecuteAsync(() => _service.DeletePriorityAsync(PriorityID));


        private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> action)
        {
            try
            {
                return Ok(await action());
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }
    }
}
