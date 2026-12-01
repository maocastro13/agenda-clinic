using AgendaClinic.Application.Abstractions;
using AgendaClinic.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;

namespace AgendaClinic.Application.Services;

/// <summary>Builds a <see cref="DoctorAgenda"/> snapshot from the database.</summary>
public sealed class AgendaLoader(IAgendaDbContext db)
{
    /// <summary>Loads the doctor's agenda across all clinics for the days between <paramref name="from"/> and <paramref name="to"/>.</summary>
    /// <remarks>One extra day is loaded on each side so buffers and travel time at the edges are considered.</remarks>
    public async Task<DoctorAgenda> LoadAsync(int doctorId, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        var windowStart = from.Date.AddDays(-1);
        var windowEnd = to.Date.AddDays(2);

        var schedules = await db.DoctorClinicSchedules.AsNoTracking()
            .Where(s => s.DoctorId == doctorId).ToListAsync(cancellationToken);
        var appointments = await db.Appointments.AsNoTracking()
            .Where(a => a.DoctorId == doctorId && a.Status != Domain.Enums.AppointmentStatus.Cancelled
                        && a.Start < windowEnd && a.End > windowStart)
            .ToListAsync(cancellationToken);
        var blocks = await db.ExternalBlocks.AsNoTracking()
            .Where(b => b.DoctorId == doctorId && b.Start < windowEnd && b.End > windowStart)
            .ToListAsync(cancellationToken);
        var travel = await db.ClinicTravelTimes.AsNoTracking().ToListAsync(cancellationToken);

        return new DoctorAgenda(doctorId, schedules, appointments, blocks, travel);
    }
}
