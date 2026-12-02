using AgendaClinic.Contracts;
using AgendaClinic.Domain.Entities;
using AgendaClinic.Domain.Scheduling;

namespace AgendaClinic.Application.Services;

/// <summary>Entity → DTO mapping.</summary>
internal static class Mapping
{
    /// <summary>Maps an appointment (with doctor, patient, procedure and services loaded) to its DTO.</summary>
    public static AppointmentDto ToDto(this Appointment a) => new()
    {
        Id = a.Id,
        DoctorId = a.DoctorId,
        DoctorName = a.Doctor?.FullName ?? string.Empty,
        ClinicId = a.ClinicId,
        PatientId = a.PatientId,
        PatientName = a.Patient?.FullName ?? string.Empty,
        ProcedureId = a.ProcedureId,
        ProcedureName = a.Procedure?.Name ?? string.Empty,
        ProcedureColor = a.Procedure?.Color ?? "#1E5AA8",
        Start = a.Start,
        End = a.End,
        OccupiedEnd = a.OccupiedEnd,
        Type = (Contracts.AppointmentType)a.Type,
        SendReminder = a.SendReminder,
        Status = (Contracts.AppointmentStatus)a.Status,
        Notes = a.Notes,
        Services = a.Services.Select(s => s.Name).ToList(),
    };

    /// <summary>Maps a patient to its DTO.</summary>
    public static PatientDto ToDto(this Patient p) => new()
    {
        Id = p.Id,
        FullName = p.FullName,
        DocumentId = p.DocumentId,
        Phone = p.Phone,
        Email = p.Email,
    };

    /// <summary>Maps a procedure to its DTO.</summary>
    public static ProcedureDto ToDto(this Procedure p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        DurationMinutes = p.DurationMinutes,
        BufferAfterMinutes = p.BufferAfterMinutes,
        Color = p.Color,
    };

    /// <summary>Maps a scheduling violation to its DTO.</summary>
    public static ViolationDto ToDto(this SchedulingViolation v) => new()
    {
        Code = v.Code.ToString(),
        Message = v.Message,
        ConflictStart = v.Conflict?.Start,
        ConflictEnd = v.Conflict?.End,
    };

    /// <summary>Normalizes the list of additional services: trimmed, non-empty, distinct, at most 10.</summary>
    public static List<AppointmentService> ToServices(this IEnumerable<string>? names) =>
        (names ?? Enumerable.Empty<string>())
            .Select(n => n?.Trim() ?? string.Empty)
            .Where(n => n.Length > 0)
            .Select(n => n.Length > 80 ? n[..80] : n)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .Select(n => new AppointmentService { Name = n })
            .ToList();
}
