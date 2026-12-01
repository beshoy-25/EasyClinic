using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Queries.SearchAppointments;

public sealed class SearchAppointmentsQueryValidator : AbstractValidator<SearchAppointmentsQuery>
{
    public SearchAppointmentsQueryValidator()
    {
        RuleFor(x => x.PatientId).GreaterThan(0).When(x => x.PatientId.HasValue);
        RuleFor(x => x.DoctorServiceId).GreaterThan(0).When(x => x.DoctorServiceId.HasValue);
        RuleFor(x => x.AppointmentStatusId).GreaterThan(0).When(x => x.AppointmentStatusId.HasValue);
    }
}
