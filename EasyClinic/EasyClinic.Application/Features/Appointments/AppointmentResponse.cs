using EasyClinic.Domain.Entities;

namespace EasyClinic.Application.Features.Appointments;

public sealed record AppointmentResponse(
    int Id, int PatientId, string PatientName,
    int DoctorServiceId, string DoctorName, string MedicalServiceName,
    int AppointmentStatusId, string AppointmentStatusName,
    DateTimeOffset AppointmentDate, decimal TotalPrice, string? Notes);

internal static class AppointmentQueryExtensions
{
    public static IQueryable<AppointmentResponse> SelectResponse(this IQueryable<Appointment> query) =>
        query.Select(a => new AppointmentResponse(
            a.Id, a.PatientId, a.Patient.Name,
            a.DoctorServiceId, a.DoctorService.Doctor.FullName, a.DoctorService.MedicalService.Name,
            a.AppointmentStatusId, a.AppointmentStatus.Name,
            a.AppointmentDate, a.TotalPrice, a.Notes));
}