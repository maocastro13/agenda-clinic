using AgendaClinic.Application.Services;
using AgendaClinic.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClinic.Api.Controllers;

/// <summary>Appointments of the calling clinic.</summary>
[Route("api/appointments")]
public sealed class AppointmentsController(AgendaQueryService queries, BookingService booking) : ClinicControllerBase
{
    /// <summary>
    /// Agenda of a day: own appointments with detail and, unless <paramref name="includeBusy"/> is false,
    /// anonymous busy blocks of other clinics and external calendars.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<AgendaDto>> GetAgenda([FromQuery] DateTime date, [FromQuery] int? doctorId, [FromQuery] bool includeBusy = true, CancellationToken ct = default) =>
        await queries.GetAgendaAsync(CallerClinicId, date, doctorId, includeBusy, ct);

    /// <summary>Days of the month with own appointments (for bolded dates in the calendar).</summary>
    [HttpGet("days")]
    public async Task<ActionResult<List<DateTime>>> GetDays([FromQuery] int year, [FromQuery] int month, [FromQuery] int? doctorId, CancellationToken ct)
    {
        if (month is < 1 or > 12 || year is < 2000 or > 2100)
        {
            return ValidationProblem("El año o el mes no son válidos.");
        }

        return await queries.GetDaysWithAppointmentsAsync(CallerClinicId, year, month, doctorId, ct);
    }

    /// <summary>One own appointment.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDto>> Get(int id, CancellationToken ct) =>
        await queries.GetAppointmentAsync(CallerClinicId, id, ct) is { } dto ? dto : NotFound();

    /// <summary>Books an appointment. Returns 409 with the next free slot when the time is not available.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ScheduleConflictResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AppointmentDto>> Create(CreateAppointmentRequest request, CancellationToken ct) =>
        ToActionResult(await booking.CreateAsync(CallerClinicId, request, ct), a => CreatedAtAction(nameof(Get), new { id = a.Id }, a));

    /// <summary>Moves or edits an own appointment. Returns 409 with the next free slot when the new time is not available.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ScheduleConflictResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AppointmentDto>> Update(int id, UpdateAppointmentRequest request, CancellationToken ct) =>
        ToActionResult(await booking.UpdateAsync(CallerClinicId, id, request, ct));

    /// <summary>Cancels an own appointment (it is kept with status Cancelled).</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AppointmentDto>> Cancel(int id, CancellationToken ct) =>
        ToActionResult(await booking.CancelAsync(CallerClinicId, id, ct));
}
