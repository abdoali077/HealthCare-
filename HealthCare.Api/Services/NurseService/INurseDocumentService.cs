using HealthCare.Api.DTOs.NurseDTo;

namespace HealthCare.Api.Services.NurseService
{
    public interface INurseDocumentService
    {
        Task<NurseDocumentDto> UploadDocumentAsync(string userId, UploadNurseDocumentDto dto, string baseUrl); // رفع مستند، بناء URL كامل
        Task<IEnumerable<NurseDocumentDto>> GetPendingDocumentsAsync(); // للمراجعة من قبل الأدمن
        Task ApproveDocumentAsync(int documentId, string adminUserId); // الموافقة على مستند
        Task RejectDocumentAsync(int documentId, string adminUserId, string reason); // رفض مستند
    }
}
