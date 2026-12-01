using System.Globalization;
using AgendaClinic.Application.Abstractions;
using AgendaClinic.Application.Common;
using AgendaClinic.Contracts;
using AgendaClinic.Domain.Entities;
using AgendaClinic.Domain.Enums;
using AgendaClinic.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using DomainStatus = AgendaClinic.Domain.Enums.AppointmentStatus;
using DomainType = AgendaClinic.Domain.Enums.AppointmentType;

namespace AgendaClinic.Application.Services;

/// <summary>
/// Books, moves and cancels appointments. "Validate + write" runs inside a database transaction that holds an
/// exclusive lock on the doctor (<see cref="IDoctorScheduleLock"/>), so two clinics booking the same doctor at the
/// same time cannot both succeed: the second one sees the first booking and gets a conflict with the next free slot.
/// </summary>
public sealed class BookingService(
    IAgendaDbContext db,
    IDoctorScheduleLock doctorLock,
    AgendaLoader loader,
    IClinicClock clock,
    IAgendaNotifier notifier)
{
    private static readonly CultureInfo Spanish = CultureInfo.GetCultureInfo("es-CO");

    /// <summary>Books an appointment in the calling clinic.</summary>
    public async Task<CommandResult<AppointmentDto>> CreateAsync(int callerClinicId, CreateAppointmentRequest request, CancellationToken ct = default)
    {
        var procedure = await db.Procedures.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProcedureId, ct);
        if (procedure is null)
        {
            return CommandResult<AppointmentDto>.Invalid(nameof(request.ProcedureId), "El procedimiento no existe.");
        }

        if (!await db.Doctors.AnyAsync(d => d.Id == request.DoctorId, ct))
        {
            return CommandResult<AppointmentDto>.Invalid(nameof(request.DoctorId), "El médico no existe.");
        }

        var patient = await db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.PatientId && p.ClinicId == callerClinicId, ct);
        if (patient is null)
        {
            return CommandResult<AppointmentDto>.Invalid(nameof(request.PatientId), "El paciente no existe en esta sede.");
        }

        var missing = patient.GetMissingRequiredFields();
        if (missing.Count > 0)
        {
            return CommandResult<AppointmentDto>.Invalid(nameof(request.PatientId), $"Faltan datos obligatorios del paciente: {string.Join(", ", missing)}.");
        }

        var start = TrimSeconds(request.Start);
        var candidate = new AppointmentCandidate(request.DoctorId, callerClinicId, start, procedure);

        await using var scope = await doctorLock.AcquireAsync(request.DoctorId, ct);

        var conflict = await CheckAsync(candidate, ct);
        if (conflict is not null)
        {
            return CommandResult<AppointmentDto>.Conflicted(conflict);
        }

        var appointment = new Appointment
        {
            DoctorId = request.DoctorId,
            ClinicId = callerClinicId,
            PatientId = patient.Id,
            ProcedureId = procedure.Id,
            Start = start,
            End = candidate.End,
            BufferAfterMinutes = procedure.BufferAfterMinutes,
            Type = (DomainType)request.Type,
            SendReminder = request.SendReminder,
            Status = DomainStatus.Booked,
            Notes = NormalizeNotes(request.Notes),
            Services = request.Services.ToServices(),
        };
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync(ct);

        await QueueReplicationAsync(appointment, ReplicationAction.Create, previousStart: null, ct);
        await db.SaveChangesAsync(ct);
        await scope.CommitAsync(ct);

        await NotifyAsync(AgendaChangeKind.Created, appointment, previousStart: null, ct);
        return CommandResult<AppointmentDto>.Ok((await LoadDtoAsync(appointment.Id, ct))!);
    }

    /// <summary>Moves or edits an appointment of the calling clinic.</summary>
    public async Task<CommandResult<AppointmentDto>> UpdateAsync(int callerClinicId, int appointmentId, UpdateAppointmentRequest request, CancellationToken ct = default)
    {
        var doctorId = await db.Appointments.AsNoTracking()
            .Where(a => a.Id == appointmentId && a.ClinicId == callerClinicId && a.Status == DomainStatus.Booked)
            .Select(a => (int?)a.DoctorId)
            .FirstOrDefaultAsync(ct);
        if (doctorId is null)
        {
            return CommandResult<AppointmentDto>.NotFound();
        }

        var procedure = await db.Procedures.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProcedureId, ct);
        if (procedure is null)
        {
            return CommandResult<AppointmentDto>.Invalid(nameof(request.ProcedureId), "El procedimiento no existe.");
        }

        var start = TrimSeconds(request.Start);
        var candidate = new AppointmentCandidate(doctorId.Value, callerClinicId, start, procedure, appointmentId);

        await using var scope = await doctorLock.AcquireAsync(doctorId.Value, ct);

        // Re-read inside the lock: it may have been cancelled meanwhile.
        var appointment = await db.Appointments.Include(a => a.Services)
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.Status == DomainStatus.Booked, ct);
        if (appointment is null)
        {
            return CommandResult<AppointmentDto>.NotFound();
        }

        var conflict = await CheckAsync(candidate, ct);
        if (conflict is not null)
        {
            return CommandResult<AppointmentDto>.Conflicted(conflict);
        }

        var previousStart = appointment.Start;
        var moved = previousStart != start || appointment.ProcedureId != procedure.Id;

        appointment.Start = start;
        appointment.End = candidate.End;
        appointment.ProcedureId = procedure.Id;
        appointment.BufferAfterMinutes = procedure.BufferAfterMinutes;
        appointment.Type = (DomainType)request.Type;
        appointment.SendReminder = request.SendReminder;
        appointment.Notes = NormalizeNotes(request.Notes);
        db.AppointmentServices.RemoveRange(appointment.Services);
        appointment.Services = request.Services.ToServices();

        if (moved)
        {
            await QueueReplicationAsync(appointment, ReplicationAction.Move, previousStart, ct);
        }

        await db.SaveChangesAsync(ct);
        await scope.CommitAsync(ct);

        await NotifyAsync(AgendaChangeKind.Updated, appointment, moved ? previousStart : null, ct);
        return CommandResult<AppointmentDto>.Ok((await LoadDtoAsync(appointment.Id, ct))!);
    }

    /// <summary>Cancels an appointment of the calling clinic; it stops blocking the doctor's agenda.</summary>
    public async Task<CommandResult<AppointmentDto>> CancelAsync(int callerClinicId, int appointmentId, CancellationToken ct = default)
    {
        var appointment = await db.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId && a.ClinicId == callerClinicId && a.Status == DomainStatus.Booked, ct);
        if (appointment is null)
        {
            return CommandResult<AppointmentDto>.NotFound();
        }

        appointment.Status = DomainStatus.Cancelled;
        await QueueReplicationAsync(appointment, ReplicationAction.Cancel, previousStart: null, ct);
        await db.SaveChangesAsync(ct);

        await NotifyAsync(AgendaChangeKind.Cancelled, appointment, previousStart: null, ct);
        return CommandResult<AppointmentDto>.Ok((await LoadDtoAsync(appointment.Id, ct))!);
    }

    /// <summary>Validates the candidate against the fresh agenda; returns the conflict or null when it can be booked.</summary>
    private async Task<ScheduleConflictResponse?> CheckAsync(AppointmentCandidate candidate, CancellationToken ct)
    {
        var now = clock.Now;
        var agenda = await loader.LoadAsync(candidate.DoctorId, candidate.Start, candidate.Start.AddDays(AvailabilityCalculator.DefaultHorizonDays), ct);
        var violations = SchedulingPolicy.Validate(candidate, agenda, now);
        if (violations.Count == 0)
        {
            return null;
        }

        var searchFrom = candidate.Start > now ? candidate.Start : now;
        var excludeSelf = candidate.ExcludeAppointmentId is int id
            ? new DoctorAgenda(agenda.DoctorId, agenda.Schedules, agenda.Appointments.Where(a => a.Id != id), agenda.ExternalBlocks, await db.ClinicTravelTimes.AsNoTracking().ToListAsync(ct))
            : agenda;

        return new ScheduleConflictResponse
        {
            Message = "El horario solicitado no está disponible.",
            Violations = violations.Select(v => v.ToDto()).ToList(),
            NextAvailableStart = AvailabilityCalculator.FindNextAvailable(excludeSelf, candidate.ClinicId, candidate.Procedure, searchFrom, now),
        };
    }

    /// <summary>Creates one task per external clinic that the doctor syncs by hand. The payload never includes patient data.</summary>
    private async Task QueueReplicationAsync(Appointment appointment, ReplicationAction action, DateTime? previousStart, CancellationToken ct)
    {
        var links = await db.ExternalCalendarLinks.AsNoTracking()
            .Where(l => l.DoctorId == appointment.DoctorId && l.Mode == ExternalSyncMode.Manual)
            .ToListAsync(ct);
        if (links.Count == 0)
        {
            return;
        }

        var doctorName = await db.Doctors.Where(d => d.Id == appointment.DoctorId).Select(d => d.FullName).FirstAsync(ct);
        var range = FormatRange(appointment.Start, appointment.OccupiedEnd);
        var text = action switch
        {
            ReplicationAction.Create => $"bloquear {range}",
            ReplicationAction.Move => $"mover el bloqueo del {FormatDay(previousStart ?? appointment.Start)} al {range}",
            _ => $"liberar {range}",
        };

        foreach (var link in links)
        {
            db.ReplicationTasks.Add(new ReplicationTask
            {
                AppointmentId = appointment.Id,
                TargetExternalClinic = link.ExternalClinicName,
                Action = action,
                Payload = $"Replicar en {link.ExternalClinicName}: {doctorName}, {text} (Ocupado, sin datos del paciente).",
                CreatedAt = clock.Now,
            });
        }
    }

    private Task NotifyAsync(AgendaChangeKind kind, Appointment appointment, DateTime? previousStart, CancellationToken ct) =>
        notifier.NotifyAsync(new AgendaChangedEvent
        {
            Kind = kind,
            AppointmentId = appointment.Id,
            DoctorId = appointment.DoctorId,
            ClinicId = appointment.ClinicId,
            Start = appointment.Start,
            End = appointment.OccupiedEnd,
            PreviousStart = previousStart,
        }, ct);

    private async Task<AppointmentDto?> LoadDtoAsync(int id, CancellationToken ct)
    {
        var appointment = await db.Appointments.AsNoTracking()
            .Include(a => a.Doctor).Include(a => a.Patient).Include(a => a.Procedure).Include(a => a.Services)
            .FirstOrDefaultAsync(a => a.Id == id, ct);
        return appointment?.ToDto();
    }

    private static DateTime TrimSeconds(DateTime value) =>
        new(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0, DateTimeKind.Unspecified);

    private static string? NormalizeNotes(string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
        {
            return null;
        }

        var trimmed = notes.Trim();
        return trimmed.Length > 500 ? trimmed[..500] : trimmed;
    }

    private static string FormatDay(DateTime value) => value.ToString("ddd dd/MM HH:mm", Spanish);

    private static string FormatRange(DateTime start, DateTime end) =>
        $"{start.ToString("ddd dd/MM", Spanish)} {start:HH:mm}–{end:HH:mm}";
}
