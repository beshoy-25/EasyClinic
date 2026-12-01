using EasyClinic.Application.Abstractions;
using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Abstractions.Persistence;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Constants;
using EasyClinic.Domain.Entities;
using EasyClinic.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace EasyClinic.Application.Features.Appointments.Commands.BookAppointment;

public sealed class BookAppointmentHandler(
    IAppDbContext context, IClinicSettings settings, TimeProvider timeProvider)
    : ICommandHandler<BookAppointmentCommand, AppointmentResponse>
{
    public async Task<Result<AppointmentResponse>> Handle(
        BookAppointmentCommand command, CancellationToken cancellationToken)
    {
        // 1) حمّل وافحص الوجود
        var patient = await context.Patients
            .FirstOrDefaultAsync(p => p.Id == command.PatientId, cancellationToken);
        if (patient is null)
            return Result.Failure<AppointmentResponse>(AppointmentErrors.PatientNotFound(command.PatientId));

        var doctorService = await context.DoctorServices
            .Include(ds => ds.Doctor)
            .Include(ds => ds.MedicalService)
            .FirstOrDefaultAsync(ds => ds.Id == command.DoctorServiceId, cancellationToken);
        if (doctorService is null)
            return Result.Failure<AppointmentResponse>(
                AppointmentErrors.DoctorServiceNotFound(command.DoctorServiceId));

        var pending = await context.AppointmentStatuses
            .FirstOrDefaultAsync(s => s.Name == AppointmentStatusNames.Pending, cancellationToken);
        if (pending is null)
            return Result.Failure<AppointmentResponse>(
                AppointmentErrors.StatusNotConfigured(AppointmentStatusNames.Pending));

        // 2) قواعد الـ Domain
        var created = Appointment.Create(
            patientId: patient.Id,
            doctorServiceId: doctorService.Id,
            appointmentStatusId: pending.Id,
            appointmentDate: command.AppointmentDate,
            servicePrice: doctorService.MedicalService.Price,
            notes: command.Notes,
            now: timeProvider.GetUtcNow(),
            openingHour: settings.OpeningHour,
            closingHour: settings.ClosingHour);

        if (created.IsFailure)
            return Result.Failure<AppointmentResponse>(created.Error);

        // 3) الحد اليومي (محتاج Database)
        var bookedThatDay = await context.Appointments.CountAsync(
            a => a.AppointmentDate.Date == command.AppointmentDate.Date, cancellationToken);
        if (bookedThatDay >= settings.MaxAppointmentsPerDay)
            return Result.Failure<AppointmentResponse>(AppointmentErrors.DailyLimitReached);

        // 4) Add بعد ما كل الفحوصات عدّت، وبعدين احفظ
        var appointment = created.Value;
        context.Appointments.Add(appointment);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(new AppointmentResponse(
            appointment.Id, patient.Id, patient.Name,
            doctorService.Id, doctorService.Doctor.FullName, doctorService.MedicalService.Name,
            pending.Id, pending.Name,
            appointment.AppointmentDate, appointment.TotalPrice, appointment.Notes));
    }
}