using AgendaClinic.Domain.Entities;

namespace AgendaClinic.Domain.Scheduling;

/// <summary>
/// Snapshot of everything that occupies a doctor's time across all clinics:
/// working hours, appointments, imported external blocks and travel times between clinics.
/// </summary>
public sealed class DoctorAgenda
{
    private readonly Dictionary<(int From, int To), int> _travelMinutes;

    /// <summary>Creates the snapshot. Items of other doctors are ignored.</summary>
    public DoctorAgenda(
        int doctorId,
        IEnumerable<DoctorClinicSchedule> schedules,
        IEnumerable<Appointment> appointments,
        IEnumerable<ExternalBlock> externalBlocks,
        IEnumerable<ClinicTravelTime> travelTimes)
    {
        DoctorId = doctorId;
        Schedules = schedules.Where(s => s.DoctorId == doctorId).ToArray();
        Appointments = appointments.Where(a => a.DoctorId == doctorId && a.IsActive).ToArray();
        ExternalBlocks = externalBlocks.Where(b => b.DoctorId == doctorId).ToArray();
        _travelMinutes = travelTimes
            .GroupBy(t => (t.FromClinicId, t.ToClinicId))
            .ToDictionary(g => g.Key, g => g.Max(t => t.Minutes));
    }

    /// <summary>Doctor that owns the agenda.</summary>
    public int DoctorId { get; }

    /// <summary>Working hours per clinic and weekday.</summary>
    public IReadOnlyList<DoctorClinicSchedule> Schedules { get; }

    /// <summary>Active (non-cancelled) appointments in every clinic.</summary>
    public IReadOnlyList<Appointment> Appointments { get; }

    /// <summary>Blocks imported from external calendars.</summary>
    public IReadOnlyList<ExternalBlock> ExternalBlocks { get; }

    /// <summary>Minutes needed to travel between two clinics; 0 for the same clinic or when not configured.</summary>
    public int GetTravelMinutes(int fromClinicId, int toClinicId)
    {
        if (fromClinicId == toClinicId)
        {
            return 0;
        }

        return _travelMinutes.TryGetValue((fromClinicId, toClinicId), out var minutes) ? minutes : 0;
    }
}
