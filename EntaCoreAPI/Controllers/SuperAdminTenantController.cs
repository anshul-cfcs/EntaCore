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
    [Route("api/super-admin/")]
    public class SuperAdminTenantController : Controller
    {
        private readonly ISuperAdminTenantService _service;

        public SuperAdminTenantController(ISuperAdminTenantService service)
        {
            _service = service;
        }
        //======================================= Tenant =============================================
        [HttpPost("TenantList")]
        public async Task<IActionResult> GetTenantList([FromHeader] string Authorization, [FromBody] TenantFilters filter)
        {
            try
            {
                var result = await _service.GetTenantListAsync(filter);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
            
        }

        [HttpPost("TenantInsUpdt")]
        public async Task<IActionResult> TenantInsUpdt([FromHeader] string Authorization, [FromBody] TenantInsUpdtRequest request)
        {
            try
            {
                var result = request.TenantID == 0 ? await _service.CreateTenantAsync(request) : await _service.UpdateTenantAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("TenantDetail/{TenantId:int}")]
        public async Task<IActionResult> GetTenantDetail(int TenantId)
        {
            try
            {
                var result = await _service.GetTenantDetailAsync(TenantId);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }

        //======================================= Tenant Admin =============================================
        [HttpPost("AdminList")]
        public async Task<IActionResult> GetAdminList([FromBody] AdminListFilterDto filter)
        {
            try
            {
                var result = await _service.AdminListAsync(filter);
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

        [HttpGet("AdminDetail/{UserLoginId:int}")]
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

        //======================================= Tenant Mail Configuration =============================================
        [HttpPost("MailConfigList")]
        public async Task<IActionResult> MailConfigurationList([FromBody] MailConfigListRequest filter)
        {
            try
            {
                var result = await _service.MailConfigListAsync(filter);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }
        [HttpGet("MailConfigDetail/{mailConfigId:guid}")]
        public async Task<IActionResult> MailConfigDetail(Guid mailConfigId)
        {
            try
            {
                var result = await _service.MailConfigDetailAsync(mailConfigId);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }
        [HttpPost("MailConfigInsUpdt")]
        public async Task<IActionResult> MailConfigInsUpdt([FromBody] MailConfigInsUpdRequest request)
        {
            try
            {
                var result = await _service.MailConfigInsUpdtAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }
    }
}
