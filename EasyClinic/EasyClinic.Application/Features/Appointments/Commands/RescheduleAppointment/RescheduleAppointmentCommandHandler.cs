using EasyClinic.Application.Abstractions;
using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Commands.RescheduleAppointment;

public sealed class RescheduleAppointmentCommandHandler(
    IAppDbContext context,
    IClinicSettings settings,
    TimeProvider timeProvider) : ICommandHandler<RescheduleAppointmentCommand>
{
    public async Task<Result> Handle(RescheduleAppointmentCommand command, CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(a => a.Id == command.AppointmentId, cancellationToken);

        if (appointment is null)
            return Result.Failure(AppointmentErrors.NotFound(command.AppointmentId));

        // مفيش تغيير فعلي: ينجح من غير فحوصات ومن غير Event
        if (command.NewDate == appointment.AppointmentDate)
            return Result.Success();

        // قاعدة محتاجة Database، فمكانها هنا
        var bookedThatDay = await context.Appointments.CountAsync(
            a => a.Id != appointment.Id && a.AppointmentDate.Date == command.NewDate.Date,
            cancellationToken);

        if (bookedThatDay >= settings.MaxAppointmentsPerDay)
            return Result.Failure(AppointmentErrors.DailyLimitReached);

        // قواعد الجدولة نفسها في الـ Entity
        var rescheduled = appointment.Reschedule(
            command.NewDate, timeProvider.GetUtcNow(), settings.OpeningHour, settings.ClosingHour);

        if (rescheduled.IsFailure)
            return rescheduled;

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}   