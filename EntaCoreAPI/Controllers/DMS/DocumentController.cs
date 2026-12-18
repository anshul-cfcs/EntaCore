using Application.DTOs;
using Application.DTOs.DMS;
using Application.Interfaces.DMS;
using Domain.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EntaCoreAPI.Controllers.DMS
{
    [ApiController]
    [Authorize]
    [Route("api/document/")]
    public class DocumentController : Controller
    {
        private readonly IDocumentService _documentService;
        public DocumentController(IDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpPost("DocumentList")]
        public async Task<IActionResult> GetDocumentList([FromBody] DocumentListRequest request)
        {
            try
            {
                var result = await _documentService.GetDocumentListAsync(request);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }

        [HttpPost("DocumentInsUpdt")]
        public async Task<IActionResult> DocumentInsUpdt([FromBody] DocumentInsUpdtRequest request)
        {
            try
            {
                var result = await _documentService.DocumentInsUpdtAsync(request, request.FileJson);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("DocumentDetail/{DocumentID:Guid}")]
        public async Task<IActionResult> DocumentDetail(Guid DocumentID)
        {
            try
            {
                var result = await _documentService.GetDocumentDetailAsync(DocumentID);
                return Ok(result);
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }

        }



        [HttpPost("DocumentAccessLogUpdt")]
        public async Task<IActionResult> DocumentAccessLogUpdt([FromBody] DocumentAccessLogUpdtRequest request)
        {
            try
            {
                var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
                return Ok(await _documentService.DocumentAccessLogUpdtAsync(request, ipAddress));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpPost("DocumentAccessLogList")]
        public async Task<IActionResult> DocumentAccessLogList([FromBody] DocumentAccessLogListRequest request)
        {
            try
            {
                return Ok(await _documentService.GetDocumentAccessLogListAsync(request));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpPost("DocumentUpdateLogList/{DocumentID:Guid}")]
        public async Task<IActionResult> DocumentUpdateLogList(Guid DocumentID)
        {
            try
            {
                return Ok(await _documentService.GetDocumentUpdateLogListAsync(DocumentID));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }



        [HttpPost("ImprovementList")]
        public async Task<IActionResult> ImprovementList([FromBody] ImprovementListRequest request)
        {
            try
            {
                return Ok(await _documentService.GetImprovementListAsync(request));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpPost("ImprovementInsUpdt")]
        public async Task<IActionResult> ImprovementInsUpdt([FromBody] ImprovementInsUpdtRequest request)
        {
            try
            {
                return Ok(await _documentService.ImprovementInsUpdtAsync(request));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }

        [HttpGet("ImprovementDetail/{ImprovementID:guid}")]
        public async Task<IActionResult> ImprovementDetail(Guid ImprovementID)
        {
            try
            {
                return Ok(await _documentService.GetImprovementDetailAsync(ImprovementID));
            }
            catch (AppException ex)
            {
                return StatusCode(ex.StatusCode, new { message = ex.Message });
            }
        }
    }
}
