namespace EasyClinic.API.DTOs.Appointment;

public sealed record RescheduleAppointmentRequest(DateTimeOffset NewDate);
public sealed record UpdateAppointmentNotesRequest(string? Notes);
public sealed record ChangeAppointmentServiceRequest(int DoctorServiceId);
public sealed record BookAppointmentRequest(int PatientId, int DoctorServiceId, DateTimeOffset AppointmentDate, string? Notes);