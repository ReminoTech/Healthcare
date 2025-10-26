using FluentValidation;
using Healthcare.Application.DTOs;

namespace Healthcare.Application.Validation;

public class AppointmentDtoValidator : AbstractValidator<AppointmentDto>
{
    public AppointmentDtoValidator()
    {
        RuleFor(x => x.DoctorId).GreaterThan(0);
        RuleFor(x => x.DurationMinutes).InclusiveBetween(5, 480);
        RuleFor(x => x.PatientName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Start).GreaterThan(DateTime.MinValue);
    }
}
