
using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.BookAppointment;

public sealed class BookAppointmentCommandValidator : AbstractValidator<BookAppointmentCommand>
{
    public BookAppointmentCommandValidator()
    {
        RuleFor(x => x.PatientId).GreaterThan(0);
        RuleFor(x => x.DoctorServiceId).GreaterThan(0);
        RuleFor(x => x.AppointmentDate).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
