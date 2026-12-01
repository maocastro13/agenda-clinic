using AgendaClinic.Application.Services;
using AgendaClinic.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace AgendaClinic.Api.Controllers;

/// <summary>Clinics, doctors and procedures.</summary>
[Route("api")]
public sealed class CatalogController(CatalogService catalog) : ClinicControllerBase
{
    /// <summary>Clinics of the network; the caller is flagged with <c>isCurrent</c>.</summary>
    [HttpGet("clinics")]
    public async Task<ActionResult<List<ClinicDto>>> GetClinics(CancellationToken ct) =>
        await catalog.GetClinicsAsync(CallerClinicId, ct);

    /// <summary>Doctors, optionally only those who work at <paramref name="clinicId"/>.</summary>
    [HttpGet("doctors")]
    public async Task<ActionResult<List<DoctorDto>>> GetDoctors([FromQuery] int? clinicId, CancellationToken ct) =>
        await catalog.GetDoctorsAsync(CallerClinicId, clinicId, ct);

    /// <summary>Procedures with duration, buffer and color.</summary>
    [HttpGet("procedures")]
    public async Task<ActionResult<List<ProcedureDto>>> GetProcedures(CancellationToken ct) =>
        await catalog.GetProceduresAsync(ct);
}
