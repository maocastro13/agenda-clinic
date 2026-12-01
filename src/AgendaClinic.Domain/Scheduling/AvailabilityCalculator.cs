using AgendaClinic.Domain.Entities;

namespace AgendaClinic.Domain.Scheduling;

/// <summary>Computes the free start times of a doctor at a clinic, using the same rules as <see cref="SchedulingPolicy"/>.</summary>
public static class AvailabilityCalculator
{
    /// <summary>Default distance between candidate start times.</summary>
    public const int DefaultStepMinutes = 15;

    /// <summary>Default number of days searched by <see cref="FindNextAvailable"/>.</summary>
    public const int DefaultHorizonDays = 14;

    /// <summary>Returns the start times on <paramref name="date"/> at which <paramref name="procedure"/> can be booked.</summary>
    /// <exception cref="ArgumentOutOfRangeException">When <paramref name="stepMinutes"/> is not positive.</exception>
    public static IReadOnlyList<DateTime> GetAvailableSlots(
        DoctorAgenda agenda, int clinicId, Procedure procedure, DateOnly date, DateTime now, int stepMinutes = DefaultStepMinutes)
    {
        if (stepMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stepMinutes), "The step must be positive.");
        }

        var step = TimeSpan.FromMinutes(stepMinutes);
        var slots = new SortedSet<DateTime>();
        var shifts = agenda.Schedules.Where(s => s.ClinicId == clinicId && s.DayOfWeek == date.DayOfWeek);

        foreach (var shift in shifts)
        {
            for (var time = shift.Start; time + procedure.Duration <= shift.End; time += step)
            {
                var start = date.ToDateTime(TimeOnly.FromTimeSpan(time));
                if (start < now)
                {
                    continue;
                }

                var candidate = new AppointmentCandidate(agenda.DoctorId, clinicId, start, procedure);
                if (SchedulingPolicy.Validate(candidate, agenda, now).Count == 0)
                {
                    slots.Add(start);
                }
            }
        }

        return slots.ToArray();
    }

    /// <summary>Finds the first bookable start at or after <paramref name="from"/>, searching <paramref name="horizonDays"/> days.</summary>
    /// <returns>The next free start, or <c>null</c> when nothing fits within the horizon.</returns>
    public static DateTime? FindNextAvailable(
        DoctorAgenda agenda, int clinicId, Procedure procedure, DateTime from, DateTime now,
        int horizonDays = DefaultHorizonDays, int stepMinutes = DefaultStepMinutes)
    {
        var firstDay = DateOnly.FromDateTime(from);

        for (var offset = 0; offset < horizonDays; offset++)
        {
            var slots = GetAvailableSlots(agenda, clinicId, procedure, firstDay.AddDays(offset), now, stepMinutes);
            foreach (var slot in slots)
            {
                if (slot >= from)
                {
                    return slot;
                }
            }
        }

        return null;
    }
}
