using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.DMS
{
    public interface IDocumentService
    {
        //============================== Document ====================================
        Task<IActionResult> GetDocumentList([FromHeader] string Authorization, [FromBody] DocumentListRequest request);
        Task<IActionResult> GetDocumentDetail(int DocumentID);
        Task<IActionResult> DocumentInsUpdt([FromHeader] string Authorization, [FromBody] DocumentInsUpdtRequest request);
    }
}
