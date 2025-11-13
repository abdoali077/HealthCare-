using FluentValidation;
using HealthCare.Api.DTOs.NurseDTo;

namespace HealthCare.Api.Validators
{
    public class CreateOrUpdateNurseProfileValidator : AbstractValidator<CreateOrUpdateNurseProfileDto>
    {
        public CreateOrUpdateNurseProfileValidator()
        {
            RuleFor(x => x.LicenseNumber)
                .NotEmpty().WithMessage("License Number is required")
                .MaximumLength(50);

            RuleFor(x => x.Qualifications)
                .NotEmpty().WithMessage("Qualifications are required");

            RuleFor(x => x.Specialties)
                .NotEmpty().WithMessage("Specialties are required");

            RuleFor(x => x.Bio)
                .MaximumLength(500).WithMessage("Bio can't exceed 500 characters");

            RuleFor(x => x.ProfileImageUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Profile image must be a valid URL");
        }
    }
}
