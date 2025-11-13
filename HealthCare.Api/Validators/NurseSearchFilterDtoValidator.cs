using FluentValidation;
using HealthCare.Api.DTOs.NurseSearchFilterDto;

namespace HealthCare.Api.Validators
{
           //     الـ pagination أرقام صحيحة.

           //الأسعار والرّيتينج ضمن نطاق منطقي.

          //التاريخ المطلوب مش يكون قديم.
    public class NurseSearchFilterDtoValidator : AbstractValidator<NurseSearchFilterDto>
    {
        public NurseSearchFilterDtoValidator()
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage("Page number must be greater than 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(5, 100)
                .WithMessage("Page size must be between 5 and 100.");

            RuleFor(x => x.MinPrice)
                .GreaterThanOrEqualTo(0)
                .When(x => x.MinPrice.HasValue)
                .WithMessage("Minimum price cannot be negative.");

            RuleFor(x => x.MaxPrice)
                .GreaterThanOrEqualTo(x => x.MinPrice ?? 0)
                .When(x => x.MaxPrice.HasValue)
                .WithMessage("Maximum price must be greater than or equal to minimum price.");

            RuleFor(x => x.MinRating)
                .InclusiveBetween(1, 5)
                .When(x => x.MinRating.HasValue)
                .WithMessage("Minimum rating must be between 1 and 5.");

            RuleFor(x => x.RequestedDateTime)
                .GreaterThanOrEqualTo(DateTime.UtcNow)
                .When(x => x.RequestedDateTime.HasValue)
                .WithMessage("Requested date must not be in the past.");
        }
    }
}
