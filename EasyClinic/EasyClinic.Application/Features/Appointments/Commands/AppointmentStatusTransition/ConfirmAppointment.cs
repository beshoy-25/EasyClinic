// ConfirmAppointment
using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Constants;
using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.AppointmentStatusTransition;

    public sealed record ConfirmAppointmentCommand(int AppointmentId) : ICommand;

    public sealed class ConfirmAppointmentCommandValidator : AbstractValidator<ConfirmAppointmentCommand>
    {
        public ConfirmAppointmentCommandValidator() => RuleFor(x => x.AppointmentId).GreaterThan(0);
    }

    public sealed class ConfirmAppointmentHandler(IAppDbContext context) : ICommandHandler<ConfirmAppointmentCommand>
    {
        public Task<Result> Handle(ConfirmAppointmentCommand command, CancellationToken cancellationToken) =>
            AppointmentStatusTransition.Apply(context, command.AppointmentId,
                AppointmentStatusNames.Confirmed, cancellationToken);
    }
