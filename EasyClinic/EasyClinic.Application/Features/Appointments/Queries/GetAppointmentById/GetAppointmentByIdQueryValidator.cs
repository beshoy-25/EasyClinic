using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Queries.GetAppointmentById;

public sealed class GetAppointmentByIdQueryValidator : AbstractValidator<GetAppointmentByIdQuery>
{
    public GetAppointmentByIdQueryValidator() => RuleFor(x => x.Id).GreaterThan(0);
}
