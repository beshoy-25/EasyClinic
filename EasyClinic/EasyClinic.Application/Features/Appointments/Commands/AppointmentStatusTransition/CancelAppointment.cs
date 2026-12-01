// CancelAppointment
using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Constants;
using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.AppointmentStatusTransition;

public sealed record CancelAppointmentCommand(int AppointmentId) : ICommand;

public sealed class CancelAppointmentCommandValidator : AbstractValidator<CancelAppointmentCommand>
{
    public CancelAppointmentCommandValidator() => RuleFor(x => x.AppointmentId).GreaterThan(0);
}

public sealed class CancelAppointmentHandler(IAppDbContext context) : ICommandHandler<CancelAppointmentCommand>
{
    public Task<Result> Handle(CancelAppointmentCommand command, CancellationToken cancellationToken) =>
        AppointmentStatusTransition.Apply(context, command.AppointmentId,
            AppointmentStatusNames.Cancelled, cancellationToken);
}