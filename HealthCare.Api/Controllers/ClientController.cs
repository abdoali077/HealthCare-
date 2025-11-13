using HealthCare.Api.DTOs.ClientDTo;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Services.ClientServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [ApiController]
    [Route("api/client")]
    [Authorize(Roles = "Client")]
    public class ClientProfileController : ControllerBase
    {
        private readonly IClientProfileService _service;
        private readonly IWebHostEnvironment _env;

        public ClientProfileController(IClientProfileService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // ---------------- Get Profile ----------------
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var profile = await _service.GetByUserIdAsync(userId);
            return Ok(profile);
        }

        // ---------------- Update Profile (Full) ----------------
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateClientProfileDto dto)
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var validator = new Validators.UpdateClientProfileValidator();
            var result = await validator.ValidateAsync(dto);
            if (!result.IsValid) return BadRequest(result.Errors);

            var updated = await _service.UpdateProfileAsync(userId, dto);
            return Ok(updated);
        }

        
        // ---------------- Update Profile Image Only ----------------
        [HttpPatch("profile-image")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProfileImage([FromForm] UpdateProfileImageDto dto)
        {
            var file = dto.File;
            if (file == null || file.Length == 0)
                return BadRequest("File must be uploaded");

            if (!file.ContentType.StartsWith("image/"))
                return BadRequest("File must be an image");

            var userId = User.Claims.First(c => c.Type == "sub").Value;

            // تأكد من وجود WebRootPath
            var webRoot = _env.WebRootPath;
            if (string.IsNullOrEmpty(webRoot))
                webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var uploadsFolder = Path.Combine(webRoot, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fileUrl = $"{baseUrl}/uploads/{uniqueFileName}";

            var updatedProfile = await _service.UpdateProfileAsync(userId, new UpdateClientProfileDto
            {
                ProfileImageUrl = fileUrl
            });

            return Ok(updatedProfile);
        }

    }
}
