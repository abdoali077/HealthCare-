using FluentValidation;
using HealthCare.Api.DTOs.ServiceRequestDTo;

namespace HealthCare.Api.Validators
{
    // Validator لتحديث أثناء الزيارة (C5)
    public class NurseVisitUpdateDtoValidator : AbstractValidator<NurseVisitUpdateDto>
    {
        public NurseVisitUpdateDtoValidator()
        {
            RuleFor(x => x.NewStatus).IsInEnum();
            RuleFor(x => x.Notes).MaximumLength(500);
        }
    }
}
