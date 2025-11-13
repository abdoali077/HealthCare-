using FluentValidation;
using HealthCare.Api.DTOs.NurseDTo;

namespace HealthCare.Api.Validators
{
    public class UploadNurseDocumentValidator : AbstractValidator<UploadNurseDocumentDto>
    {
        public UploadNurseDocumentValidator()
        {
            RuleFor(x => x.Type)
                .IsInEnum().WithMessage("Invalid document type");

            RuleFor(x => x.File)
                .NotNull().WithMessage("File must be uploaded")
                .Must(f => f.Length > 0).WithMessage("File can't be empty")
                .Must(f => f.Length <= 5 * 1024 * 1024).WithMessage("File can't exceed 5 MB")
                .Must(f => f.ContentType.StartsWith("image/") || f.ContentType == "application/pdf")
                .WithMessage("File must be an image or PDF");
        }
    }
}
