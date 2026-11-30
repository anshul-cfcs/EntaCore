using Application.DTOs;
using Application.Interfaces;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.Design;

namespace EntaCoreAPI.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/super-admin/company")]
    public class SuperAdminCompanyController : Controller
    {
        private readonly ISuperAdminCompanyService _service;

        public SuperAdminCompanyController(ISuperAdminCompanyService service)
        {
            _service = service;
        }
        //======================================= Company =============================================
        [HttpPost("CompanyList")]
        public async Task<IActionResult> GetCompanyList([FromHeader] string Authorization, [FromBody] CompanyFilters filter)
        {
            try
            {
                var result = await _service.GetCompanyListAsync(filter);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
            
        }

        [HttpPost("CompanyInsUpdt")]
        public async Task<IActionResult> CompanyInsUpdt([FromHeader] string Authorization, [FromBody] CompanyInsUpdtRequest request)
        {
            try
            {
                var result = request.CompanyID == 0 ? await _service.CreateCompanyAsync(request) : await _service.UpdateCompanyAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("{companyId:int}")]
        public async Task<IActionResult> GetCompanyDetail(int companyId)
        {
            try
            {
                var result = await _service.GetCompanyDetailAsync(companyId);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }

        //======================================= Company Admin =============================================
        [HttpPost("AdminList")]
        public async Task<IActionResult> GetAdminList([FromBody] AdminListFilterDto filter)
        {
            try
            {
                var result = await _service.GetAdminListAsync(filter);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpPost("AdminInsUpdt")]
        public async Task<IActionResult> AdminInsUpdt([FromBody] AdminInsUpdtRequestDto request)
        {
            try
            {
                var result = await _service.AdminInsUpdtAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("{UserLoginId:int}")]
        public async Task<IActionResult> AdminDetail(int UserLoginId)
        {
            try
            {
                var result = await _service.AdminDetailAsync(UserLoginId);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        //======================================= Company Mail Configuration =============================================
    }
}
