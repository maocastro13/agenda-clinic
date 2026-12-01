using AgendaClinic.Domain.Entities;

namespace AgendaClinic.Domain.Scheduling;

/// <summary>An appointment that someone wants to book or move.</summary>
/// <param name="DoctorId">Doctor.</param>
/// <param name="ClinicId">Clinic where it would take place.</param>
/// <param name="Start">Requested start.</param>
/// <param name="Procedure">Procedure, which defines duration and buffer.</param>
/// <param name="ExcludeAppointmentId">When moving an appointment, its id, so its current slot is not treated as a conflict.</param>
public sealed record AppointmentCandidate(int DoctorId, int ClinicId, DateTime Start, Procedure Procedure, int? ExcludeAppointmentId = null)
{
    /// <summary>End of the procedure itself.</summary>
    public DateTime End => Start.Add(Procedure.Duration);

    /// <summary>End including the buffer: when the doctor is free again.</summary>
    public DateTime OccupiedEnd => End.Add(Procedure.BufferAfter);
}
