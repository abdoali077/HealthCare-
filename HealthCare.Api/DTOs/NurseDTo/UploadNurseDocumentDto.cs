using HealthCare.Api.Enums;
using System.ComponentModel.DataAnnotations;

namespace HealthCare.Api.DTOs.NurseDTo
{
    public class UploadNurseDocumentDto
    {
        [Required]
        public DocumentType Type { get; set; }

        [Required]
        public IFormFile File { get; set; } // ملف يُرفع من الواجهة الأمامية
    }
}
