using EasyClinic.Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyClinic.Application.Features.Appointments.Queries.SearchAppointments;
public sealed record SearchAppointmentsQuery(
    int? PatientId, int? DoctorServiceId, int? AppointmentStatusId, DateTimeOffset? AppointmentDate)
    : IQuery<IReadOnlyList<AppointmentResponse>>;
