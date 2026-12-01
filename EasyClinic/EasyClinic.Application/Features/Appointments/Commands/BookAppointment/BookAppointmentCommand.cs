using EasyClinic.Application.Abstractions.Messaging;

namespace EasyClinic.Application.Features.Appointments.Commands.BookAppointment;
    public sealed record BookAppointmentCommand(
        int PatientId, int DoctorServiceId, DateTimeOffset AppointmentDate, string? Notes)
        : ICommand<AppointmentResponse>;