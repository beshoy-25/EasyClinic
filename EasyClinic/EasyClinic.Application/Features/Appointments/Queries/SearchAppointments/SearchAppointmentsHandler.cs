using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Queries.SearchAppointments;

public sealed class SearchAppointmentsHandler(IAppDbContext context)
    : IQueryHandler<SearchAppointmentsQuery, IReadOnlyList<AppointmentResponse>>
{
    public async Task<Result<IReadOnlyList<AppointmentResponse>>> Handle(
        SearchAppointmentsQuery query, CancellationToken cancellationToken)
    {
        var appointments = context.Appointments.AsNoTracking().AsQueryable();

        if (query.PatientId.HasValue)
            appointments = appointments.Where(a => a.PatientId == query.PatientId.Value);

        if (query.DoctorServiceId.HasValue)
            appointments = appointments.Where(a => a.DoctorServiceId == query.DoctorServiceId.Value);

        if (query.AppointmentStatusId.HasValue)
            appointments = appointments.Where(a => a.AppointmentStatusId == query.AppointmentStatusId.Value);

        if (query.AppointmentDate.HasValue)
        {
            var start = new DateTimeOffset(query.AppointmentDate.Value.Date, query.AppointmentDate.Value.Offset);
            var end = start.AddDays(1);
            appointments = appointments.Where(a => a.AppointmentDate >= start && a.AppointmentDate < end);
        }

        var list = await appointments.SelectResponse().ToListAsync(cancellationToken);
        return Result.Success<IReadOnlyList<AppointmentResponse>>(list);
    }
}