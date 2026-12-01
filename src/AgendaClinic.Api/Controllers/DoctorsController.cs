using AgendaClinic.Application.Services;
using AgendaClinic.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClinic.Api.Controllers;

/// <summary>Doctor availability.</summary>
[Route("api/doctors")]
public sealed class DoctorsController(AgendaQueryService queries) : ClinicControllerBase
{
    /// <summary>
    /// Free start times of the doctor on <paramref name="date"/> for <paramref name="procedureId"/>, considering
    /// every clinic, buffers, travel time and external blocks. <paramref name="clinicId"/> defaults to the caller.
    /// </summary>
    [HttpGet("{id:int}/availability")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AvailabilityDto>> GetAvailability(int id, [FromQuery] DateTime date, [FromQuery] int procedureId, [FromQuery] int? clinicId, CancellationToken ct) =>
        await queries.GetAvailabilityAsync(id, clinicId ?? CallerClinicId, procedureId, date, ct) is { } dto ? dto : NotFound();
}
