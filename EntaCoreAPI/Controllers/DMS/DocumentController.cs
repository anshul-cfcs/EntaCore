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
        public async Task<IActionResult> GetTenantList([FromHeader] string Authorization, [FromBody] DocumentListRequest request)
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
        public async Task<IActionResult> DocumentInsUpdt([FromHeader] string Authorization, [FromBody] DocumentInsUpdtRequest request)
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
    }
}
