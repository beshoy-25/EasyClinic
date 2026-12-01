using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Features.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyClinic.Application.Features.Doctors.Queries;
public sealed record GetDoctorScheduleQuery(int DoctorId, DateTimeOffset Date)
    : IQuery<IReadOnlyList<AppointmentResponse>>;
