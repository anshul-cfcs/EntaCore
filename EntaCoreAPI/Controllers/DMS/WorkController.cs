using Application.DTOs.DMS;
using Application.Interfaces.DMS;
using Application.Services.DMS;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace EntaCoreAPI.Controllers.DMS
{
    [ApiController]
    [Authorize]
    [Route("api/work/")]
    public class WorkController : Controller
    {
        private readonly IWorkService _workService;
        public WorkController(IWorkService workService)
        {
            _workService = workService;
        }

        [HttpPost("WorkList")]
        public async Task<IActionResult> GetWorkList([FromBody] WorkListRequest request)
        {
            try
            {
                var result = await _workService.GetWorkListAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }

        [HttpPost("WorkInsUpdt")]
        public async Task<IActionResult> WorkInsUpdt([FromBody] WorkInsUpdtRequest request)
        {
            try
            {
                var result = await _workService.WorkInsUpdtAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("WorkDetail/{WorkID:Guid}")]
        public async Task<IActionResult> WorkDetail(Guid WorkID)
        {
            try
            {
                var result = await _workService.GetWorkDetailAsync(WorkID);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }
    }
}
