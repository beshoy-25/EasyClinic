using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Queries.GetAppointmentById;

public sealed class GetAppointmentByIdHandler(IAppDbContext context)
    : IQueryHandler<GetAppointmentByIdQuery, AppointmentResponse>
{
    public async Task<Result<AppointmentResponse>> Handle(
        GetAppointmentByIdQuery query, CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .AsNoTracking()
            .Where(a => a.Id == query.Id)
            .SelectResponse()
            .FirstOrDefaultAsync(cancellationToken);

        return appointment is null
            ? Result.Failure<AppointmentResponse>(AppointmentErrors.NotFound(query.Id))
            : Result.Success(appointment);
    }
}