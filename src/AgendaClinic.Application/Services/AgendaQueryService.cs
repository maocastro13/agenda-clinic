using AgendaClinic.Application.Abstractions;
using AgendaClinic.Contracts;
using AgendaClinic.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using DomainStatus = AgendaClinic.Domain.Enums.AppointmentStatus;

namespace AgendaClinic.Application.Services;

/// <summary>
/// Agenda queries with the privacy filter: the calling clinic sees full detail only of its own appointments;
/// appointments of other clinics and external blocks are returned as anonymous <see cref="BusyBlockDto"/>.
/// </summary>
public sealed class AgendaQueryService(IAgendaDbContext db, AgendaLoader loader, IClinicClock clock)
{
    /// <summary>Agenda of <paramref name="date"/> for the calling clinic.</summary>
    /// <param name="callerClinicId">Clinic identified by the API key.</param>
    /// <param name="date">Day.</param>
    /// <param name="doctorId">Optional doctor filter; without it, every doctor who works at the calling clinic.</param>
    /// <param name="includeBusyBlocks">Whether to include busy time of other clinics and external calendars.</param>
    /// <param name="ct">Cancellation token.</param>
    public async Task<AgendaDto> GetAgendaAsync(int callerClinicId, DateTime date, int? doctorId, bool includeBusyBlocks, CancellationToken ct = default)
    {
        var dayStart = date.Date;
        var dayEnd = dayStart.AddDays(1);

        var own = await db.Appointments.AsNoTracking()
            .Include(a => a.Doctor).Include(a => a.Patient).Include(a => a.Procedure).Include(a => a.Services)
            .Where(a => a.ClinicId == callerClinicId && a.Status != DomainStatus.Cancelled
                        && a.Start < dayEnd && a.End > dayStart
                        && (doctorId == null || a.DoctorId == doctorId))
            .OrderBy(a => a.Start)
            .ToListAsync(ct);

        var agenda = new AgendaDto { Appointments = own.Select(a => a.ToDto()).ToList() };
        if (!includeBusyBlocks)
        {
            return agenda;
        }

        var doctorIds = doctorId is int single
            ? new List<int> { single }
            : await db.DoctorClinicSchedules.Where(s => s.ClinicId == callerClinicId).Select(s => s.DoctorId).Distinct().ToListAsync(ct);

        var others = await db.Appointments.AsNoTracking()
            .Where(a => doctorIds.Contains(a.DoctorId) && a.ClinicId != callerClinicId && a.Status != DomainStatus.Cancelled
                        && a.Start < dayEnd && a.End > dayStart)
            .Select(a => new { a.DoctorId, a.Start, a.End, a.BufferAfterMinutes })
            .ToListAsync(ct);
        agenda.BusyBlocks.AddRange(others.Select(a => new BusyBlockDto
        {
            DoctorId = a.DoctorId,
            Start = a.Start,
            End = a.End.AddMinutes(a.BufferAfterMinutes),
            Label = ApiConventions.OtherClinicBusyLabel,
            Kind = BusyBlockKind.OtherClinic,
        }));

        var external = await db.ExternalBlocks.AsNoTracking()
            .Where(b => doctorIds.Contains(b.DoctorId) && b.Start < dayEnd && b.End > dayStart)
            .ToListAsync(ct);
        agenda.BusyBlocks.AddRange(external.Select(b => new BusyBlockDto
        {
            DoctorId = b.DoctorId,
            Start = b.Start,
            End = b.End,
            Label = ApiConventions.ExternalBusyLabel,
            Kind = BusyBlockKind.External,
        }));

        agenda.BusyBlocks.Sort((x, y) => x.Start.CompareTo(y.Start));
        return agenda;
    }

    /// <summary>Days of the month with appointments of the calling clinic (for <c>MonthCalendar.BoldedDates</c>).</summary>
    public async Task<List<DateTime>> GetDaysWithAppointmentsAsync(int callerClinicId, int year, int month, int? doctorId, CancellationToken ct = default)
    {
        var monthStart = new DateTime(year, month, 1);
        var monthEnd = monthStart.AddMonths(1);

        var starts = await db.Appointments.AsNoTracking()
            .Where(a => a.ClinicId == callerClinicId && a.Status != DomainStatus.Cancelled
                        && a.Start >= monthStart && a.Start < monthEnd
                        && (doctorId == null || a.DoctorId == doctorId))
            .Select(a => a.Start)
            .ToListAsync(ct);

        return starts.Select(s => s.Date).Distinct().OrderBy(d => d).ToList();
    }

    /// <summary>One appointment of the calling clinic, or null if it does not exist or belongs to another clinic.</summary>
    public async Task<AppointmentDto?> GetAppointmentAsync(int callerClinicId, int id, CancellationToken ct = default)
    {
        var appointment = await db.Appointments.AsNoTracking()
            .Include(a => a.Doctor).Include(a => a.Patient).Include(a => a.Procedure).Include(a => a.Services)
            .FirstOrDefaultAsync(a => a.Id == id && a.ClinicId == callerClinicId, ct);
        return appointment?.ToDto();
    }

    /// <summary>Free start times of a doctor at a clinic on a day, or null if the doctor or procedure does not exist.</summary>
    public async Task<AvailabilityDto?> GetAvailabilityAsync(int doctorId, int clinicId, int procedureId, DateTime date, CancellationToken ct = default)
    {
        var procedure = await db.Procedures.AsNoTracking().FirstOrDefaultAsync(p => p.Id == procedureId, ct);
        if (procedure is null || !await db.Doctors.AnyAsync(d => d.Id == doctorId, ct))
        {
            return null;
        }

        var agenda = await loader.LoadAsync(doctorId, date.Date, date.Date, ct);
        var slots = AvailabilityCalculator.GetAvailableSlots(agenda, clinicId, procedure, DateOnly.FromDateTime(date), clock.Now);

        return new AvailabilityDto
        {
            DoctorId = doctorId,
            ClinicId = clinicId,
            ProcedureId = procedureId,
            Date = date.Date,
            Slots = slots.ToList(),
        };
    }
}
