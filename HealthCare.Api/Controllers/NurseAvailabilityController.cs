using HealthCare.Api.DTOs.NurseAvailability;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Services.ServicesOfNurse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [ApiController]
    [Route("api/nurse/availability")]
    [Authorize(Roles = "Nurse")]
    public class NurseAvailabilityController : ControllerBase
    {
        private readonly INurseAvailabilityService _service;

        public NurseAvailabilityController(INurseAvailabilityService service)
        {
            _service = service;
        }

        // ---------------- Get all availability for nurse ----------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            // افترض ان عندك طريقة لتحويل userId لـ nurseId
            var availabilities = await _service.GetByNurseIdAsync(int.Parse(userId));
            return Ok(availabilities);
        }

        // ---------------- Create or update availability ----------------
        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate([FromBody] CreateOrUpdateAvailabilityDto dto)
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var result = await _service.CreateOrUpdateAsync(int.Parse(userId), dto);
            if (!result.IsSuccess) return BadRequest(result.Message);
            return Ok(result.Data);
        }

        // ---------------- Get available slots for a specific date ----------------
        [HttpGet("available")]
        public async Task<IActionResult> GetAvailable([FromQuery] DateTime date)
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var slots = await _service.GetAvailableSlotsAsync(int.Parse(userId), date);
            return Ok(slots);
        }
    }
}
