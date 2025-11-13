using FluentValidation;
using HealthCare.Api.DTOs.ServiceRequestDTo;

namespace HealthCare.Api.Validators
{
    // Validator لإنشاء طلب خدمة جديد (C1)
    public class CreateServiceRequestDtoValidator : AbstractValidator<CreateServiceRequestDto>
    {
        public CreateServiceRequestDtoValidator()
        {
            RuleFor(x => x.ServiceTypeId).GreaterThan(0).WithMessage("ServiceTypeId must be provided");
            RuleFor(x => x.RequestedDateTime)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("RequestedDateTime must be in the future");
            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(500).WithMessage("Address too long");
            RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0");
        }
    }
}
