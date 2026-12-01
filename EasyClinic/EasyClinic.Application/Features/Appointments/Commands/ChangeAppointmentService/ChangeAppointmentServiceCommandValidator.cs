using FluentValidation;

public sealed class ChangeAppointmentServiceCommandValidator : AbstractValidator<ChangeAppointmentServiceCommand>
{
    public ChangeAppointmentServiceCommandValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
        RuleFor(x => x.DoctorServiceId).GreaterThan(0);
    }
}
