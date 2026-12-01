using EasyClinic.Application.Features.Appointments.Commands.UpdateAppointmentNotes;
using FluentValidation;

namespace EasyClinic.Application.Features.Appointments.Commands.UpdateAppointmentNotes;

public sealed class UpdateAppointmentNotesCommandValidator : AbstractValidator<UpdateAppointmentNotesCommand>
{
    public UpdateAppointmentNotesCommandValidator()
    {
        RuleFor(x => x.AppointmentId).GreaterThan(0);
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
