using HealthCare.Api.DTOs.ClientDTo;
using HealthCare.Api.DTOs.NurseDTo;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Services.NurseService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers
{
    [ApiController]
    [Route("api/nurse")]
    [Authorize(Roles = "Nurse")]
    public class NurseController : ControllerBase
    {
        private readonly INurseProfileService _profileService;
        private readonly INurseDocumentService _documentService;
        private readonly IWebHostEnvironment _env;

        public NurseController(INurseProfileService profileService, INurseDocumentService documentService, IWebHostEnvironment env)
        {
            _profileService = profileService;
            _documentService = documentService;
            _env = env;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var profile = await _profileService.GetByUserIdAsync(userId);
            return Ok(profile);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] CreateOrUpdateNurseProfileDto dto)
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var validator = new Validators.CreateOrUpdateNurseProfileValidator();
            var result = await validator.ValidateAsync(dto);
            if (!result.IsValid) return BadRequest(result.Errors);

            var updated = await _profileService.UpdateProfileAsync(userId, dto);
            return Ok(updated);
        }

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

            var updatedProfile = await _profileService.UpdateProfileAsync(userId, new CreateOrUpdateNurseProfileDto
            {
                ProfileImageUrl = fileUrl
            });

            return Ok(updatedProfile);
        }

        [HttpPost("documents/upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadDocument([FromForm] UploadNurseDocumentDto dto)
        {
            var userId = User.Claims.First(c => c.Type == "sub").Value;
            var validator = new Validators.UploadNurseDocumentValidator();
            var result = await validator.ValidateAsync(dto);
            if (!result.IsValid) return BadRequest(result.Errors);

            var webRoot = _env.WebRootPath;
            if (string.IsNullOrEmpty(webRoot))
                webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

            var uploadsFolder = Path.Combine(webRoot, "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{dto.File.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fileUrl = $"{baseUrl}/uploads/{uniqueFileName}";

            var documentDto = await _documentService.UploadDocumentAsync(userId, dto, fileUrl);
            return Ok(documentDto);
        }
    }
}
