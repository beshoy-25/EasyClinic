using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Application.Features.Appointments.Commands.UpdateAppointmentNotes;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Commands.UpdateAppointmentNotes;

public sealed class UpdateAppointmentNotesHandler(IAppDbContext context)
    : ICommandHandler<UpdateAppointmentNotesCommand>
{
    public async Task<Result> Handle(UpdateAppointmentNotesCommand command, CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(a => a.Id == command.AppointmentId, cancellationToken);
        if (appointment is null)
            return Result.Failure(AppointmentErrors.NotFound(command.AppointmentId));

        var notes = string.IsNullOrWhiteSpace(command.Notes) ? null : command.Notes.Trim();
        appointment.UpdateNotes(notes);

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}