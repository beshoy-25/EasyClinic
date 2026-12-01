using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Application.Features.Appointments;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Doctors.Queries;

public sealed class GetDoctorScheduleHandler(IAppDbContext context)
    : IQueryHandler<GetDoctorScheduleQuery, IReadOnlyList<AppointmentResponse>>
{
    public async Task<Result<IReadOnlyList<AppointmentResponse>>> Handle(
        GetDoctorScheduleQuery query, CancellationToken cancellationToken)
    {
        if (!await context.Doctors.AnyAsync(d => d.Id == query.DoctorId, cancellationToken))
            return Result.Failure<IReadOnlyList<AppointmentResponse>>(DoctorErrors.NotFound(query.DoctorId));

        var start = new DateTimeOffset(query.Date.Date, query.Date.Offset);
        var end = start.AddDays(1);

        var schedule = await context.Appointments
            .AsNoTracking()
            .Where(a => a.DoctorService.DoctorId == query.DoctorId
                     && a.AppointmentDate >= start && a.AppointmentDate < end)
            .OrderBy(a => a.AppointmentDate)
            .SelectResponse()
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<AppointmentResponse>>(schedule);
    }
}
