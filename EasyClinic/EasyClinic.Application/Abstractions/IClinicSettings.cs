namespace EasyClinic.Application.Abstractions;

public interface IClinicSettings
{
    int OpeningHour { get; }
    int ClosingHour { get; }
    int MaxAppointmentsPerDay { get; }
}