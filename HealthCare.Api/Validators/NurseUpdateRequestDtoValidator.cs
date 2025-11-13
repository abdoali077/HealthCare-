using FluentValidation;
using HealthCare.Api.DTOs.ServiceRequestDTo;

namespace HealthCare.Api.Validators
{
    // Validator لتحديث بواسطة Nurse (C3)
    public class NurseUpdateRequestDtoValidator : AbstractValidator<NurseUpdateRequestDto>
    {
        public NurseUpdateRequestDtoValidator()
        {
            RuleFor(x => x.NewStatus).IsInEnum();
        }
    }
}
