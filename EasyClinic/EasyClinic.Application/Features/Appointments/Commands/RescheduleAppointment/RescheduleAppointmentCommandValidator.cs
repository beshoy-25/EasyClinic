using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.RescheduleAppointment;

public sealed class RescheduleAppointmentCommandValidator : AbstractValidator<RescheduleAppointmentCommand>
{
    public RescheduleAppointmentCommandValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
        RuleFor(x => x.NewDate).NotEmpty();   // التاريخ الافتراضي (0001-01-01) بيتعامل كأنه فاضي
    }
}