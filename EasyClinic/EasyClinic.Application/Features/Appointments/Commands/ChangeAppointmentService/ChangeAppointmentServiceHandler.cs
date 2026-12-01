using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Errors;
using Microsoft.EntityFrameworkCore;

public sealed class ChangeAppointmentServiceHandler(IAppDbContext context)
    : ICommandHandler<ChangeAppointmentServiceCommand>
{
    public async Task<Result> Handle(ChangeAppointmentServiceCommand command, CancellationToken cancellationToken)
    {
        var appointment = await context.Appointments
            .FirstOrDefaultAsync(a => a.Id == command.AppointmentId, cancellationToken);
        if (appointment is null)
            return Result.Failure(AppointmentErrors.NotFound(command.AppointmentId));

        // نفس الخدمة: مفيش تغيير، فالسعر ما يتلمسش
        if (appointment.DoctorServiceId == command.DoctorServiceId)
            return Result.Success();

        var doctorService = await context.DoctorServices
            .Include(ds => ds.MedicalService)
            .FirstOrDefaultAsync(ds => ds.Id == command.DoctorServiceId, cancellationToken);
        if (doctorService is null)
            return Result.Failure(AppointmentErrors.DoctorServiceNotFound(command.DoctorServiceId));

        appointment.ChangeDoctorService(doctorService.Id, doctorService.MedicalService.Price);

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}