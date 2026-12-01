using EasyClinic.Application.Abstractions.Messaging;

public sealed record ChangeAppointmentServiceCommand(int AppointmentId, int DoctorServiceId) : ICommand;
