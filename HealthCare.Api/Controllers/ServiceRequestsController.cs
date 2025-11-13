using HealthCare.Api.DTOs.ServiceRequestDTo;
using HealthCare.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceRequestsController : ControllerBase
    {
        private readonly IServiceRequestService _service;

        public ServiceRequestsController(IServiceRequestService service)
        {
            _service = service;
        }

        // ---------------- C1: Client creates request ----------------
        [HttpPost]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> CreateRequest([FromBody] CreateServiceRequestDto dto)
        {
            var userId = User.Identity.Name; // أو User.FindFirst(ClaimTypes.NameIdentifier).Value
            var result = await _service.CreateRequestAsync(userId, dto);
            return Ok(result);
        }

        // ---------------- جلب طلب حسب Id ----------------
        [HttpGet("{id}")]
        [Authorize]
        public async Task<IActionResult> GetRequestById(int id)
        {
            var result = await _service.GetRequestByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // ---------------- جلب كل طلبات العميل ----------------
        [HttpGet("user")]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> GetRequestsByUser()
        {
            var userId = User.Identity.Name;
            var results = await _service.GetRequestsByUserAsync(userId);
            return Ok(results);
        }

        // ---------------- جلب كل طلبات الممرضة ----------------
        [HttpGet("nurse")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> GetRequestsByNurse()
        {
            var nurseId = User.Identity.Name;
            var results = await _service.GetRequestsByNurseAsync(nurseId);
            return Ok(results);
        }

        // ---------------- C2: Admin updates request (Approve/Reject/Edit) ----------------
        [HttpPut("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminUpdateRequest(int id, [FromBody] AdminUpdateServiceRequestDto dto)
        {
            var adminId = User.Identity.Name;
            var result = await _service.AdminUpdateRequestAsync(id, dto, adminId);
            return Ok(result);
        }

        // ---------------- C3: Nurse accepts/declines ----------------
        [HttpPut("nurse/{id}")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> NurseUpdateRequest(int id, [FromBody] NurseUpdateRequestDto dto)
        {
            var nurseId = User.Identity.Name;
            var result = await _service.NurseUpdateRequestAsync(id, dto, nurseId);
            return Ok(result);
        }

        // ---------------- C5: Nurse updates status during visit ----------------
        [HttpPut("nurse/visit/{id}")]
        [Authorize(Roles = "Nurse")]
        public async Task<IActionResult> NurseVisitUpdate(int id, [FromBody] NurseVisitUpdateDto dto)
        {
            var result = await _service.NurseVisitUpdateAsync(id, dto);
            return Ok(result);
        }

        // ---------------- C6: Client rates Nurse ----------------
        [HttpPost("rate/{id}")]
        [Authorize(Roles = "Client")]
        public async Task<IActionResult> RateNurse(int id, [FromBody] ClientRateNurseDto dto)
        {
            var result = await _service.RateNurseAsync(id, dto);
            return Ok(result);
        }
    }
}
