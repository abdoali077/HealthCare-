using FluentValidation;
using HealthCare.Api.DTOs.NurseAvailability;

namespace HealthCare.Api.Validators
{
        //    يوم الأسبوع لازم يكون صالح.

       //بداية الوقت قبل نهاية الوقت.

       //التاريخ المحدد(لو موجود) مش يكون في الماضي.
    public class CreateOrUpdateAvailabilityDtoValidator : AbstractValidator<CreateOrUpdateAvailabilityDto>
    {
        public CreateOrUpdateAvailabilityDtoValidator()
        {
            RuleFor(x => x.DayOfWeek)
                .IsInEnum()
                .WithMessage("Invalid day of week.");

            RuleFor(x => x.StartTime)
                .LessThan(x => x.EndTime)
                .WithMessage("Start time must be before end time.");

            RuleFor(x => x.EndTime)
                .GreaterThan(x => x.StartTime)
                .WithMessage("End time must be after start time.");

            RuleFor(x => x)
                .Must(x => x.SpecificDate == null || x.SpecificDate >= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Specific date must not be in the past.");
        }
    }
}
