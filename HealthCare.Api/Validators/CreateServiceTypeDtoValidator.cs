using FluentValidation;
using HealthCare.Api.DTOs.NurseServiceTypeDTo;

namespace HealthCare.Api.Validators
{
    public class CreateServiceTypeDtoValidator : AbstractValidator<CreateServiceTypeDto>
    {
        public CreateServiceTypeDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Service type name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Description))
                .WithMessage("Description cannot exceed 500 characters.");
        }
    }
}
