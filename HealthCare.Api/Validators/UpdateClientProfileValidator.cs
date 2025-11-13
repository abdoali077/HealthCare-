using FluentValidation;
using HealthCare.Api.DTOs.ClientDTo;

namespace HealthCare.Api.Validators
{
    public class UpdateClientProfileValidator : AbstractValidator<UpdateClientProfileDto>
    {
        public UpdateClientProfileValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required")
                .MaximumLength(100);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Phone number is required")
                .Matches(@"^\+?\d{7,15}$").WithMessage("Phone number is invalid");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(200);

            RuleFor(x => x.ProfileImageUrl)
                .Must(url => string.IsNullOrEmpty(url) || Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Profile image must be a valid URL");
        }
    }
}
