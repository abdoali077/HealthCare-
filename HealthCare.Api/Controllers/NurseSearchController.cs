using HealthCare.Api.DTOs.NurseSearchFilterDto;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Services.ServicesOfNurse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [ApiController]
    [Route("api/nurses/search")]
    [Authorize]
    public class NurseSearchController : ControllerBase
    {
        private readonly INurseSearchService _service;

        public NurseSearchController(INurseSearchService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Search([FromBody] NurseSearchFilterDto filter)
        {
            var result = await _service.SearchNursesAsync(filter);
            return Ok(result);
        }
    }
}
