// CompleteAppointment
using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Constants;
using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.AppointmentStatusTransition;

public sealed record CompleteAppointmentCommand(int AppointmentId) : ICommand;

public sealed class CompleteAppointmentCommandValidator : AbstractValidator<CompleteAppointmentCommand>
{
    public CompleteAppointmentCommandValidator() => RuleFor(x => x.AppointmentId).GreaterThan(0);
}

public sealed class CompleteAppointmentHandler(IAppDbContext context) : ICommandHandler<CompleteAppointmentCommand>
{
    public Task<Result> Handle(CompleteAppointmentCommand command, CancellationToken cancellationToken) =>
        AppointmentStatusTransition.Apply(context, command.AppointmentId,
            AppointmentStatusNames.Completed, cancellationToken);
}