using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.DeleteAppointment;

public sealed class DeleteAppointmentCommandValidator : AbstractValidator<DeleteAppointmentCommand>
{
    public DeleteAppointmentCommandValidator() => RuleFor(x => x.AppointmentId).GreaterThan(0);
}
