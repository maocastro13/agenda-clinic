using AgendaClinic.Application.Abstractions;
using AgendaClinic.Application.Common;
using AgendaClinic.Contracts;
using AgendaClinic.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgendaClinic.Application.Services;

/// <summary>Read-only catalogs (clinics, doctors, procedures) and patients of the calling clinic.</summary>
public sealed class CatalogService(IAgendaDbContext db)
{
    /// <summary>All clinics of the network, flagging the caller.</summary>
    public async Task<List<ClinicDto>> GetClinicsAsync(int callerClinicId, CancellationToken ct = default)
    {
        var clinics = await db.Clinics.AsNoTracking().OrderBy(c => c.Name).ToListAsync(ct);
        return clinics.Select(c => new ClinicDto
        {
            Id = c.Id,
            Name = c.Name,
            Address = c.Address,
            Color = c.Color,
            IsCurrent = c.Id == callerClinicId,
        }).ToList();
    }

    /// <summary>Doctors, optionally only those with working hours at <paramref name="clinicId"/>.</summary>
    public async Task<List<DoctorDto>> GetDoctorsAsync(int callerClinicId, int? clinicId, CancellationToken ct = default)
    {
        var doctors = await db.Doctors.AsNoTracking().Include(d => d.Schedules).OrderBy(d => d.FullName).ToListAsync(ct);

        return doctors
            .Where(d => clinicId is null || d.Schedules.Any(s => s.ClinicId == clinicId))
            .Select(d => new DoctorDto
            {
                Id = d.Id,
                FullName = d.FullName,
                Specialty = d.Specialty,
                PhotoUrl = d.PhotoUrl,
                ClinicIds = d.Schedules.Select(s => s.ClinicId).Distinct().OrderBy(id => id).ToArray(),
                WorkingDaysAtCurrentClinic = d.Schedules.Where(s => s.ClinicId == callerClinicId)
                    .Select(s => s.DayOfWeek).Distinct().OrderBy(day => day).ToArray(),
                BusyFeedPath = d.Schedules.Any(s => s.ClinicId == callerClinicId) ? FederationService.BusyFeedPath(d.Id, d.IcsToken) : null,
            })
            .ToList();
    }

    /// <summary>All procedures.</summary>
    public async Task<List<ProcedureDto>> GetProceduresAsync(CancellationToken ct = default) =>
        (await db.Procedures.AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct)).Select(p => p.ToDto()).ToList();

    /// <summary>Patients of the calling clinic whose name or document contains <paramref name="search"/>.</summary>
    public async Task<List<PatientDto>> SearchPatientsAsync(int callerClinicId, string? search, CancellationToken ct = default)
    {
        var query = db.Patients.AsNoTracking().Where(p => p.ClinicId == callerClinicId);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.FullName.Contains(term) || p.DocumentId.Contains(term));
        }

        var patients = await query.OrderBy(p => p.FullName).Take(50).ToListAsync(ct);
        return patients.Select(p => p.ToDto()).ToList();
    }

    /// <summary>Registers a patient in the calling clinic after checking the required data.</summary>
    public async Task<CommandResult<PatientDto>> CreatePatientAsync(int callerClinicId, CreatePatientRequest request, CancellationToken ct = default)
    {
        var patient = new Patient
        {
            ClinicId = callerClinicId,
            FullName = request.FullName?.Trim() ?? string.Empty,
            DocumentId = request.DocumentId?.Trim() ?? string.Empty,
            Phone = request.Phone?.Trim() ?? string.Empty,
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
        };

        var missing = patient.GetMissingRequiredFields();
        if (missing.Count > 0)
        {
            return CommandResult<PatientDto>.Invalid("patient", $"Faltan datos obligatorios: {string.Join(", ", missing)}.");
        }

        if (await db.Patients.AnyAsync(p => p.ClinicId == callerClinicId && p.DocumentId == patient.DocumentId, ct))
        {
            return CommandResult<PatientDto>.Invalid(nameof(request.DocumentId), "Ya existe un paciente con ese documento en esta sede.");
        }

        db.Patients.Add(patient);
        await db.SaveChangesAsync(ct);
        return CommandResult<PatientDto>.Ok(patient.ToDto());
    }
}
