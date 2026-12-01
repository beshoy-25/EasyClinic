using EasyClinic.Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyClinic.Application.Features.Appointments.Commands.DeleteAppointment;

public sealed record DeleteAppointmentCommand(int AppointmentId) : ICommand;
