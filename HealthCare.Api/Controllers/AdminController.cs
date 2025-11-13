using HealthCare.Api.Interfaces;
using HealthCare.Api.Services.NurseService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly INurseDocumentService _documentService;

        public AdminController(INurseDocumentService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet("documents/pending")]
        public async Task<IActionResult> GetPendingDocuments()
        {
            var docs = await _documentService.GetPendingDocumentsAsync();
            return Ok(docs);
        }

        [HttpPost("documents/{id}/approve")]
        public async Task<IActionResult> ApproveDocument(int id)
        {
            var adminId = User.Claims.First(c => c.Type == "sub").Value;
            await _documentService.ApproveDocumentAsync(id, adminId);
            return Ok(new { message = "Document approved" });
        }

        [HttpPost("documents/{id}/reject")]
        public async Task<IActionResult> RejectDocument(int id, [FromBody] string reason)
        {
            var adminId = User.Claims.First(c => c.Type == "sub").Value;
            await _documentService.RejectDocumentAsync(id, adminId, reason);
            return Ok(new { message = "Document rejected" });
        }
    }
}
