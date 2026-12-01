using AgendaClinic.Domain.Enums;

namespace AgendaClinic.Domain.Scheduling;

/// <summary>
/// Business rules that decide whether an appointment can be booked:
/// past dates, working hours, interval overlap with buffers, travel time between clinics and external blocks.
/// </summary>
public static class SchedulingPolicy
{
    /// <summary>Validates a candidate against the doctor's agenda.</summary>
    /// <param name="candidate">Appointment to book or move.</param>
    /// <param name="agenda">Doctor's agenda across all clinics.</param>
    /// <param name="now">Current wall-clock time.</param>
    /// <returns>Every violation found; empty when the appointment can be booked.</returns>
    public static IReadOnlyList<SchedulingViolation> Validate(AppointmentCandidate candidate, DoctorAgenda agenda, DateTime now)
    {
        if (candidate.Procedure.DurationMinutes <= 0)
        {
            return new[] { new SchedulingViolation(ViolationCode.InvalidRange, "El procedimiento debe tener una duración mayor que cero.") };
        }

        var violations = new List<SchedulingViolation>();

        if (candidate.Start < now)
        {
            violations.Add(new SchedulingViolation(ViolationCode.PastDate, "No se pueden agendar citas en fechas u horas pasadas."));
        }

        if (!IsWithinWorkingHours(candidate, agenda))
        {
            violations.Add(new SchedulingViolation(
                ViolationCode.OutsideWorkingHours,
                $"El horario {candidate.Start:HH:mm}–{candidate.End:HH:mm} está fuera de la jornada del médico en esta sede."));
        }

        CheckAppointments(candidate, agenda, violations);
        CheckExternalBlocks(candidate, agenda, violations);

        return violations;
    }

    /// <summary>The procedure itself (without buffer) must fit inside one shift of the doctor at that clinic and weekday.</summary>
    private static bool IsWithinWorkingHours(AppointmentCandidate candidate, DoctorAgenda agenda)
    {
        if (candidate.End.Date != candidate.Start.Date)
        {
            return false;
        }

        var startTime = candidate.Start.TimeOfDay;
        var endTime = candidate.End.TimeOfDay;

        foreach (var shift in agenda.Schedules)
        {
            if (shift.ClinicId == candidate.ClinicId
                && shift.DayOfWeek == candidate.Start.DayOfWeek
                && shift.Start <= startTime
                && endTime <= shift.End)
            {
                return true;
            }
        }

        return false;
    }

    private static void CheckAppointments(AppointmentCandidate candidate, DoctorAgenda agenda, List<SchedulingViolation> violations)
    {
        var candidateRange = new TimeRange(candidate.Start, candidate.OccupiedEnd);

        foreach (var existing in agenda.Appointments)
        {
            if (existing.Id == candidate.ExcludeAppointmentId)
            {
                continue;
            }

            var existingRange = new TimeRange(existing.Start, existing.OccupiedEnd);

            if (candidateRange.Overlaps(existingRange))
            {
                violations.Add(new SchedulingViolation(
                    ViolationCode.Overlap,
                    $"El médico ya tiene una cita de {existingRange.Start:HH:mm} a {existingRange.End:HH:mm}.",
                    existingRange));
                continue;
            }

            // Different clinic: the doctor needs travel time after leaving one clinic and before arriving at the other.
            var minutesToCandidate = agenda.GetTravelMinutes(existing.ClinicId, candidate.ClinicId);
            var minutesFromCandidate = agenda.GetTravelMinutes(candidate.ClinicId, existing.ClinicId);
            var existingWithTravel = new TimeRange(existing.Start, existingRange.End.AddMinutes(minutesToCandidate));
            var candidateWithTravel = new TimeRange(candidate.Start, candidateRange.End.AddMinutes(minutesFromCandidate));

            var existingIsBefore = existing.Start < candidate.Start;
            var conflicts = existingIsBefore
                ? candidateRange.Overlaps(existingWithTravel)
                : candidateWithTravel.Overlaps(existingRange);

            if (conflicts)
            {
                var minutes = existingIsBefore ? minutesToCandidate : minutesFromCandidate;
                violations.Add(new SchedulingViolation(
                    ViolationCode.TravelTime,
                    $"El médico necesita {minutes} min de traslado entre sedes (tiene otra cita de {existingRange.Start:HH:mm} a {existingRange.End:HH:mm}).",
                    existingRange));
            }
        }
    }

    private static void CheckExternalBlocks(AppointmentCandidate candidate, DoctorAgenda agenda, List<SchedulingViolation> violations)
    {
        var candidateRange = new TimeRange(candidate.Start, candidate.OccupiedEnd);

        foreach (var block in agenda.ExternalBlocks)
        {
            var blockRange = new TimeRange(block.Start, block.End);
            if (candidateRange.Overlaps(blockRange))
            {
                violations.Add(new SchedulingViolation(
                    ViolationCode.ExternalBlock,
                    $"El médico está ocupado en otra agenda ({block.Source}) de {blockRange.Start:HH:mm} a {blockRange.End:HH:mm}.",
                    blockRange));
            }
        }
    }
}
