using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Commands.DeleteAppointment;

public sealed class DeleteAppointmentHandler(IAppDbContext context) : ICommandHandler<DeleteAppointmentCommand>
{
    public async Task<Result> Handle(DeleteAppointmentCommand command, CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(a => a.Id == command.AppointmentId, cancellationToken);
        if (appointment is null)
            return Result.Failure(AppointmentErrors.NotFound(command.AppointmentId));

        context.Appointments.Remove(appointment);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}