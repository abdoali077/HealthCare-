using FluentValidation;
using HealthCare.Api.DTOs.ServiceRequestDTo;

namespace HealthCare.Api.Validators
{
    // Validator لتحديث حالة الطلب العام
    public class UpdateServiceRequestStatusDtoValidator : AbstractValidator<UpdateServiceRequestStatusDto>
    {
        public UpdateServiceRequestStatusDtoValidator()
        {
            RuleFor(x => x.NewStatus).IsInEnum().WithMessage("Invalid status");
            RuleFor(x => x.NewPrice).GreaterThan(0).When(x => x.NewPrice.HasValue);
        }
    }
}
