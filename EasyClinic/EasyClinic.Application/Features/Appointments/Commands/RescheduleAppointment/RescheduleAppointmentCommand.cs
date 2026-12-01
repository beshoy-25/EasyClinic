    using EasyClinic.Application.Abstractions.Messaging;

namespace EasyClinic.Application.Features.Appointments.Commands.RescheduleAppointment;

public sealed record RescheduleAppointmentCommand(int AppointmentId, DateTimeOffset NewDate) : ICommand;
