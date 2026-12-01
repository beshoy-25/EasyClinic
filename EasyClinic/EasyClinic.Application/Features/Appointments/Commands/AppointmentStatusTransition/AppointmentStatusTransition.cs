using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Commands.AppointmentStatusTransition;

internal static class AppointmentStatusTransition
{
    public static async Task<Result> Apply(
        IAppDbContext context, int appointmentId, string statusName, CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId, cancellationToken);
        if (appointment is null)
            return Result.Failure(AppointmentErrors.NotFound(appointmentId));

        var statusId = await context.AppointmentStatuses
            .Where(s => s.Name == statusName)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (statusId is null)
            return Result.Failure(AppointmentErrors.StatusNotConfigured(statusName));

        appointment.ChangeStatus(statusId.Value);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}