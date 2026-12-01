using EasyClinic.API.Auth;
using EasyClinic.API.Data;
using EasyClinic.API.DTOs.Appointment;
using EasyClinic.API.DTOs.Doctor;
using EasyClinic.API.DTOs.DoctorService;
using EasyClinic.API.Extensions;
using EasyClinic.API.Options;
using EasyClinic.Application.Abstractions.Messaging;
using EasyClinic.Application.Features.Appointments;
using EasyClinic.Application.Features.Appointments.Commands.AppointmentStatusTransition;
using EasyClinic.Application.Features.Appointments.Commands.BookAppointment;
using EasyClinic.Application.Features.Appointments.Commands.DeleteAppointment;
using EasyClinic.Application.Features.Appointments.Commands.RescheduleAppointment;
using EasyClinic.Application.Features.Appointments.Commands.UpdateAppointmentNotes;
using EasyClinic.Application.Features.Appointments.Queries.GetAppointmentById;
using EasyClinic.Application.Features.Appointments.Queries.SearchAppointments;
using EasyClinic.Domain.Abstractions;
using EasyClinic.Domain.Entities;
using EasyClinic.Domain.Errors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EasyClinic.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = Policies.StaffOnly)]
    public class AppointmentController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ClinicSettings _settings;
        private readonly TimeProvider _timeProvider;

        public AppointmentController(
            AppDbContext context,
            IOptions<ClinicSettings> options,
            TimeProvider timeProvider)
        {
            _context = context;
            _settings = options.Value;
            _timeProvider = timeProvider;
        }
        //private ObjectResult ProblemFrom(Error error) =>
        //        Problem(statusCode: error.Type.ToStatusCode(), title: error.Code, detail: error.Description);

        #region Oled Get All
        ///// <summary>
        ///// Retrieves all appointments.
        ///// </summary>
        ///// <param name="patientId">Optional. Returns only the appointments of this pation.</param>
        ///// <param name="doctorServiceId">Optional. Returns only the appointments of this doctor.</param>
        ///// <param name="appointmentDate">Optional. Returns only the appointments of this date.</param>
        ///// <param name="appointmentStatusId">Optional. Returns only the appointments of this status.</param>
        ///// <param name="cancellationToken">Cancels the query if the client disconnects.</param>
        ///// <response code="200">The list of appointments (empty if none match).</response>
        ///// <response code="401">The user is not authenticated.</response>
        //[HttpGet]
        //[ProducesResponseType<IEnumerable<AppointmentDTO>>(StatusCodes.Status200OK)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        //public async Task<ActionResult<IEnumerable<AppointmentDTO>>> GetAll(
        //    [FromQuery] int? patientId,
        //    [FromQuery] int? doctorServiceId,
        //    [FromQuery] int? appointmentStatusId,
        //    [FromQuery] DateTimeOffset? appointmentDate,
        //    CancellationToken cancellationToken)
        //{

        //    var query = _context.Appointments.AsQueryable();

        //    if (patientId.HasValue)
        //        query = query.Where(a => a.PatientId == patientId.Value);

        //    if (doctorServiceId.HasValue)
        //        query = query.Where(a => a.DoctorServiceId == doctorServiceId.Value);

        //    if (appointmentStatusId.HasValue)
        //        query = query.Where(a => a.AppointmentStatusId == appointmentStatusId.Value);

        //    if (appointmentDate.HasValue)
        //    {
        //        var startOfDay = appointmentDate.Value.Date;
        //        var endOfDay = startOfDay.AddDays(1);

        //        query = query.Where(a => a.AppointmentDate >= startOfDay && a.AppointmentDate < endOfDay);
        //    }   

        //    var appointment = await query
        //        .Select(a => new AppointmentDTO
        //        {
        //            Id = a.Id,
        //            AppointmentDate = a.AppointmentDate,
        //            AppointmentStatusId = a.AppointmentStatusId,
        //            AppointmentStatusName = a.AppointmentStatus.Name,
        //            DoctorServiceId = a.DoctorServiceId,
        //            DoctorName = a.DoctorService.Doctor.FullName,
        //            MedicalServiceName = a.DoctorService.MedicalService.Name,
        //            PatientId = a.PatientId,
        //            PatientName = a.Patient.Name,
        //            TotalPrice = a.TotalPrice,
        //            Notes = a.Notes
        //        }).ToListAsync(cancellationToken);

        //    return Ok(appointment);
        //}
        #endregion
        #region Oled Get By Id
        ///// <summary>
        ///// Retrieves a appointment by id.
        ///// </summary>
        ///// <param name="id">The appointment id (1 or greater).</param>
        ///// <param name="cancellationToken">Cancels the query if the client disconnects.</param>
        ///// <response code="200">The appointment was found.</response>
        ///// <response code="401">The user is not authenticated.</response>
        ///// <response code="404">No appointment exists with this id.</response>
        //[HttpGet("{id:int:min(1)}")]
        //[ProducesResponseType<AppointmentDTO>(StatusCodes.Status200OK)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        //public async Task<ActionResult<AppointmentDTO>> GetById(int id, CancellationToken cancellationToken)
        //{
        //    var appointment = await _context.Appointments
        //        .Where(a => a.Id == id)
        //        .Select(a => new AppointmentDTO
        //        {
        //            Id = a.Id,
        //            AppointmentDate = a.AppointmentDate,
        //            AppointmentStatusId = a.AppointmentStatusId,
        //            AppointmentStatusName = a.AppointmentStatus.Name,
        //            DoctorServiceId = a.DoctorServiceId,
        //            DoctorName = a.DoctorService.Doctor.FullName,
        //            MedicalServiceName = a.DoctorService.MedicalService.Name,
        //            PatientId = a.PatientId,
        //            PatientName = a.Patient.Name,
        //            TotalPrice = a.TotalPrice,
        //            Notes = a.Notes
        //        }).FirstOrDefaultAsync(cancellationToken);

        //    if (appointment is null)
        //        return NotFound();

        //    return Ok(appointment);
        //}
        #endregion
        #region Oled Create CRUD      

        ///// <summary>
        ///// Creates a new appointment.
        ///// </summary>
        ///// <param name="dto">The appointment data.</param>
        ///// <response code="201">The appointment was created.</response>
        ///// <response code="400">Invalid data: a date in the past, outside working hours, or an id that does not exist.</response>
        ///// <response code="401">The user is not authenticated.</response>
        ///// <response code="403">The user does not have permission to create appointments.</response>
        ///// <response code="409">The maximum number of appointments for that day has been reached.</response>
        //[HttpPost]
        //[Authorize(Policy = Policies.StaffOnly)]
        //[Consumes("application/json")]
        //[ProducesResponseType<AppointmentDTO>(StatusCodes.Status201Created)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
        //[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        //public async Task<ActionResult<AppointmentDTO>> Create(CreateAppointmentDTO dto)
        //{            
        //    var patientExist = await _context.Patients.AnyAsync(p => p.Id == dto.PatientId);
        //    if (!patientExist)
        //        return this.ToProblem(AppointmentErrors.PatientNotFound(dto.PatientId));

        //    var appointmentStatusExist = await _context.AppointmentStatuses.AnyAsync(d => d.Id == dto.AppointmentStatusId);
        //    if (!appointmentStatusExist)
        //        return this.ToProblem(AppointmentErrors.StatusNotFound(dto.AppointmentStatusId));

        //    // جوه الـ DoctorService، هنوصل لـ MedicalService.Price
        //    var doctorService = await _context.DoctorServices
        //        .Include(ds => ds.MedicalService)
        //        .Include(ds => ds.Doctor)
        //        .FirstOrDefaultAsync(ds => ds.Id == dto.DoctorServiceId);

        //    if (doctorService is null)
        //        return this.ToProblem(AppointmentErrors.DoctorServiceNotFound(dto.DoctorServiceId));

        //    // 2) قواعد الحجز نفسها (من غير Database) جوه الـ Entity
        //    var result = Appointment.Create(
        //        patientId: dto.PatientId,
        //        doctorServiceId: dto.DoctorServiceId,
        //        appointmentStatusId: dto.AppointmentStatusId,
        //        appointmentDate: dto.AppointmentDate,
        //        servicePrice: doctorService.MedicalService.Price,
        //        notes: dto.Notes,
        //        now: _timeProvider.GetUtcNow(),
        //        openingHour: _settings.OpeningHour,
        //        closingHour: _settings.ClosingHour);

        //    if (result.IsFailure)
        //        return this.ToProblem(result.Error);

        //    var appointment = result.Value;

        //    var appointmentsPerDay = await _context.Appointments
        //            .CountAsync(a => a.AppointmentDate.Date == dto.AppointmentDate.Date);

        //    if (appointmentsPerDay >= _settings.MaxAppointmentsPerDay)
        //        return this.ToProblem(AppointmentErrors.DailyLimitReached);

        //    _context.Appointments.Add(appointment);
        //    await _context.SaveChangesAsync();

        //    var appointmentStatus = await _context.AppointmentStatuses.FindAsync(dto.AppointmentStatusId);
        //    var patient = await _context.Patients.FindAsync(dto.PatientId);

        //    var resultDto = new AppointmentDTO
        //    {
        //        Id = appointment.Id,
        //        AppointmentStatusId = appointment.AppointmentStatusId,
        //        AppointmentStatusName = appointmentStatus!.Name,
        //        DoctorServiceId = appointment.DoctorServiceId,
        //        DoctorName = doctorService.Doctor.FullName,
        //        MedicalServiceName = doctorService.MedicalService.Name,
        //        PatientId = appointment.PatientId,
        //        PatientName = patient!.Name,
        //        AppointmentDate = appointment.AppointmentDate,
        //        TotalPrice = appointment.TotalPrice,
        //        Notes = appointment.Notes
        //    };

        //    return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, resultDto);
        //}
        #endregion
        #region Old Update CRUD      
        //[HttpPut("{id:int:min(1)}")]
        //public async Task<IActionResult> Update(int id, CreateAppointmentDTO dto)
        //{
        //    var appointment = await _context.Appointments.FindAsync(id);
        //    if (appointment is null)
        //        return NotFound();

        //    if (!await _context.Patients.AnyAsync(p => p.Id == dto.PatientId))
        //        return this.ToProblem(AppointmentErrors.PatientNotFound(dto.PatientId));

        //    if (!await _context.AppointmentStatuses.AnyAsync(s => s.Id == dto.AppointmentStatusId))
        //        return this.ToProblem(AppointmentErrors.StatusNotFound(dto.AppointmentStatusId));

        //    var doctorService = await _context.DoctorServices
        //        .Include(ds => ds.MedicalService)
        //        .FirstOrDefaultAsync(ds => ds.Id == dto.DoctorServiceId);
        //    if (doctorService is null)
        //        return this.ToProblem(AppointmentErrors.DoctorServiceNotFound(dto.DoctorServiceId));

        //    // ليه الشرط ده؟ جاوب في آخر الرد
        //    if (dto.AppointmentDate != appointment.AppointmentDate)
        //    {
        //        var rescheduled = appointment.Reschedule(
        //            dto.AppointmentDate, _timeProvider.GetUtcNow(),
        //            _settings.OpeningHour, _settings.ClosingHour);

        //        if (rescheduled.IsFailure)
        //            return this.ToProblem(rescheduled.Error);
        //    }

        //    if (dto.DoctorServiceId != appointment.DoctorServiceId)
        //        appointment.ChangeDoctorService(dto.DoctorServiceId, doctorService.MedicalService.Price);

        //    appointment.ChangePatient(dto.PatientId);
        //    appointment.ChangeStatus(dto.AppointmentStatusId);
        //    appointment.UpdateNotes(dto.Notes);

        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}


        //[HttpPatch("{id:int:min(1)}")]
        //public async Task<IActionResult> Patch(int id, PatchAppointmentDTO dto)
        //{
        //    var appointment = await _context.Appointments.FindAsync(id);
        //    if (appointment is null)
        //        return NotFound();

        //    if (dto.PatientId.HasValue)
        //    {
        //        if (!await _context.Patients.AnyAsync(p => p.Id == dto.PatientId.Value))
        //            return this.ToProblem(AppointmentErrors.PatientNotFound(dto.PatientId.Value));

        //        appointment.ChangePatient(dto.PatientId.Value);
        //    }

        //    if (dto.AppointmentStatusId.HasValue)
        //    {
        //        if (!await _context.AppointmentStatuses.AnyAsync(s => s.Id == dto.AppointmentStatusId.Value))
        //            return this.ToProblem(AppointmentErrors.StatusNotFound(dto.AppointmentStatusId.Value));

        //        appointment.ChangeStatus(dto.AppointmentStatusId.Value);
        //    }

        //    if (dto.DoctorServiceId.HasValue && dto.DoctorServiceId.Value != appointment.DoctorServiceId)
        //    {
        //        var doctorService = await _context.DoctorServices
        //            .Include(ds => ds.MedicalService)
        //            .FirstOrDefaultAsync(ds => ds.Id == dto.DoctorServiceId.Value);

        //        if (doctorService is null)
        //            return this.ToProblem(AppointmentErrors.DoctorServiceNotFound(dto.DoctorServiceId.Value));

        //        appointment.ChangeDoctorService(doctorService.Id, doctorService.MedicalService.Price);
        //    }

        //    if (dto.AppointmentDate.HasValue && dto.AppointmentDate.Value != appointment.AppointmentDate)
        //    {
        //        var rescheduled = appointment.Reschedule(
        //            dto.AppointmentDate.Value, _timeProvider.GetUtcNow(),
        //            _settings.OpeningHour, _settings.ClosingHour);

        //        if (rescheduled.IsFailure)
        //            return this.ToProblem(rescheduled.Error);
        //    }

        //    if (dto.Notes is not null)
        //        appointment.UpdateNotes(dto.Notes);

        //    await _context.SaveChangesAsync();
        //    return NoContent();
        //}
        #endregion
        #region Oled Delete
        //[HttpDelete("{id:int:min(1)}")]
        //[Authorize(Policy = Policies.StaffOnly)]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var appointment = await _context.Appointments.FindAsync(id);

        //    if (appointment is null)
        //        return NotFound();

        //    _context.Appointments.Remove(appointment);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
        #endregion

        // كانت Create
        [HttpPost]
        [Authorize(Policy = Policies.StaffOnly)]   // قرار: موظف الاستقبال هو اللي بيحجز (كان AdminOnly)
        [ProducesResponseType<AppointmentResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AppointmentResponse>> Book(
            BookAppointmentRequest request,
            [FromServices] ICommandHandler<BookAppointmentCommand, AppointmentResponse> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(
                new BookAppointmentCommand(request.PatientId, request.DoctorServiceId, request.AppointmentDate, request.Notes),
                cancellationToken);

            if (result.IsFailure)
                return this.ToProblem(result.Error);

            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }

        [HttpGet("{id:int:min(1)}")]
        [ProducesResponseType<AppointmentResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(
            int id, [FromServices] IQueryHandler<GetAppointmentByIdQuery, AppointmentResponse> handler,
            CancellationToken cancellationToken)
            => this.OkOrProblem(await handler.Handle(new GetAppointmentByIdQuery(id), cancellationToken));

        [HttpGet]
        [ProducesResponseType<IReadOnlyList<AppointmentResponse>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery] int? patientId, [FromQuery] int? doctorServiceId,
            [FromQuery] int? appointmentStatusId, [FromQuery] DateTimeOffset? appointmentDate,
            [FromServices] IQueryHandler<SearchAppointmentsQuery, IReadOnlyList<AppointmentResponse>> handler,
            CancellationToken cancellationToken)
            => this.OkOrProblem(await handler.Handle(
                new SearchAppointmentsQuery(patientId, doctorServiceId, appointmentStatusId, appointmentDate),
                cancellationToken));

        [HttpDelete("{id:int:min(1)}")]
        [Authorize(Policy = Policies.AdminOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(
            int id, [FromServices] ICommandHandler<DeleteAppointmentCommand> handler, CancellationToken cancellationToken)
            => this.NoContentOrProblem(await handler.Handle(new DeleteAppointmentCommand(id), cancellationToken));


        // Updateds

        /// <summary>Moves an existing appointment to a new date and time.</summary>
        /// <response code="204">The appointment was rescheduled.</response>
        /// <response code="400">The date is in the past or outside working hours.</response>
        /// <response code="404">The appointment does not exist.</response>
        /// <response code="409">The new day has reached its appointment limit.</response>
        [HttpPost("{id:int:min(1)}/reschedule")]
        [Authorize(Policy = Policies.StaffOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Reschedule(
            int id,
            RescheduleAppointmentRequest request,
            [FromServices] ICommandHandler<RescheduleAppointmentCommand> handler,
            CancellationToken cancellationToken)
        {
            var result = await handler.Handle(new RescheduleAppointmentCommand(id, request.NewDate), cancellationToken);

            if (result.IsFailure)
                return this.ToProblem(result.Error);

            return NoContent();
        }

        /// <summary>Updates or clears the appointment notes.</summary>
        [HttpPut("{id:int:min(1)}/notes")]
        [Authorize(Policy = Policies.StaffOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateNotes(
            int id, UpdateAppointmentNotesRequest request,
            [FromServices] ICommandHandler<UpdateAppointmentNotesCommand> handler, CancellationToken cancellationToken)
            => this.NoContentOrProblem(await handler.Handle(new UpdateAppointmentNotesCommand(id, request.Notes), cancellationToken));

        /// <summary>Marks the appointment as confirmed.</summary>
        [HttpPost("{id:int:min(1)}/confirm")]
        [Authorize(Policy = Policies.StaffOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Confirm(
            int id, [FromServices] ICommandHandler<ConfirmAppointmentCommand> handler, CancellationToken cancellationToken)
            => this.NoContentOrProblem(await handler.Handle(new ConfirmAppointmentCommand(id), cancellationToken));

        /// <summary>Marks the appointment as completed.</summary>
        [HttpPost("{id:int:min(1)}/complete")]
        [Authorize(Policy = Policies.StaffOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Complete(
            int id, [FromServices] ICommandHandler<CompleteAppointmentCommand> handler, CancellationToken cancellationToken)
            => this.NoContentOrProblem(await handler.Handle(new CompleteAppointmentCommand(id), cancellationToken));

        /// <summary>Cancels the appointment (it stays in the history).</summary>
        [HttpPost("{id:int:min(1)}/cancel")]
        [Authorize(Policy = Policies.StaffOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Cancel(
            int id, [FromServices] ICommandHandler<CancelAppointmentCommand> handler, CancellationToken cancellationToken)
            => this.NoContentOrProblem(await handler.Handle(new CancelAppointmentCommand(id), cancellationToken));

        /// <summary>Changes the doctor service of an appointment and re-captures the price.</summary>
        [HttpPut("{id:int:min(1)}/service")]
        [Authorize(Policy = Policies.StaffOnly)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeService(
            int id, ChangeAppointmentServiceRequest request,
            [FromServices] ICommandHandler<ChangeAppointmentServiceCommand> handler, CancellationToken cancellationToken)
            => this.NoContentOrProblem(await handler.Handle(
                new ChangeAppointmentServiceCommand(id, request.DoctorServiceId), cancellationToken));

    }
}
