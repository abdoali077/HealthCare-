using HealthCare.Api.DTOs.NurseDTo;
using HealthCare.Api.Enums;
using HealthCare.Api.Interfaces;
using HealthCare.Api.Models;

namespace HealthCare.Api.Services.NurseService
{
    public class NurseDocumentService : INurseDocumentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NurseDocumentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // رفع مستند وربطه بالبروفايل
        public async Task<NurseDocumentDto> UploadDocumentAsync(string userId, UploadNurseDocumentDto dto, string baseUrl)
        {
            var profile = await _unitOfWork.NurseProfiles.GetByUserIdAsync(userId);
            if (profile == null) throw new Exception("Nurse profile not found");

            // إنشاء كائن المستند
            var document = new NurseDocument
            {
                NurseProfileId = profile.Id,
                Type = dto.Type,
                FilePath = $"{baseUrl}/uploads/{dto.File.FileName}", // بناء URL كامل
                Status = DocumentStatus.PendingVerification,
                UploadedAt = DateTime.UtcNow
            };

            await _unitOfWork.NurseDocuments.AddAsync(document);
            await _unitOfWork.CommitAsync();

            // تحويل إلى DTO
            return new NurseDocumentDto
            {
                Id = document.Id,
                Type = document.Type,
                FileUrl = document.FilePath,
                Status = document.Status,
                UploadedAt = document.UploadedAt
            };
        }

        // جلب المستندات Pending للمراجعة
        public async Task<IEnumerable<NurseDocumentDto>> GetPendingDocumentsAsync()
        {
            var docs = await _unitOfWork.NurseDocuments.GetPendingVerificationAsync();
            return docs.Select(d => new NurseDocumentDto
            {
                Id = d.Id,
                Type = d.Type,
                FileUrl = d.FilePath ?? string.Empty,
                Status = d.Status,
                RejectionReason = d.RejectionReason ?? string.Empty,
                UploadedAt = d.UploadedAt
            });
        }

        // الموافقة على مستند
        public async Task ApproveDocumentAsync(int documentId, string adminUserId)
        {
            var doc = (await _unitOfWork.NurseDocuments.GetByIdAsync(documentId))
                      ?? throw new Exception("Document not found");

            doc.Status = DocumentStatus.Approved;
            _unitOfWork.NurseDocuments.Update(doc);
            await _unitOfWork.CommitAsync();

            // TODO: إرسال إشعار للممرضة
        }

        // رفض مستند
        public async Task RejectDocumentAsync(int documentId, string adminUserId, string reason)
        {
            var doc = (await _unitOfWork.NurseDocuments.GetByIdAsync(documentId))
                      ?? throw new Exception("Document not found");

            doc.Status = DocumentStatus.Rejected;
            doc.RejectionReason = reason;

            _unitOfWork.NurseDocuments.Update(doc);
            await _unitOfWork.CommitAsync();

            // TODO: إرسال إشعار للممرضة
        }
    }
}
