using FluentValidation;
using HealthCare.Api.DTOs.ServiceRequestDTo;

namespace HealthCare.Api.Validators
{
    // Validator لتقييم Nurse (C6)
    public class ClientRateNurseDtoValidator : AbstractValidator<ClientRateNurseDto>
    {
        public ClientRateNurseDtoValidator()
        {
            RuleFor(x => x.Rating).InclusiveBetween(1, 5);
            RuleFor(x => x.Comment).MaximumLength(500);
        }
    }
}

