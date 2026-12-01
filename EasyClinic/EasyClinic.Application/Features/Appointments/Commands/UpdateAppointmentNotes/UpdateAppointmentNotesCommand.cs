using EasyClinic.Application.Abstractions.Messaging;

namespace EasyClinic.Application.Features.Appointments.Commands.UpdateAppointmentNotes;
    public sealed record UpdateAppointmentNotesCommand(int AppointmentId, string? Notes) : ICommand;
