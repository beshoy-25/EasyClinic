using FluentValidation;

namespace EasyClinic.Application.Features.Doctors.Queries;

public sealed class GetDoctorScheduleQueryValidator : AbstractValidator<GetDoctorScheduleQuery>
{
    public GetDoctorScheduleQueryValidator()
    {
        RuleFor(x => x.DoctorId).GreaterThan(0);
        RuleFor(x => x.Date).NotEmpty();
    }
}
