using FluentValidation;
using HealthCare.Api.DTOs.ServiceRequestDTo;

namespace HealthCare.Api.Validators
{
    // Validator لتحديث بواسطة Admin (C2)
    public class AdminUpdateServiceRequestDtoValidator : AbstractValidator<AdminUpdateServiceRequestDto>
    {
        public AdminUpdateServiceRequestDtoValidator()
        {
            RuleFor(x => x.NewStatus).IsInEnum();
            RuleFor(x => x.NewPrice).GreaterThan(0).When(x => x.NewPrice.HasValue);
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }
}
