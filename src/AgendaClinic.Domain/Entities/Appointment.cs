using AgendaClinic.Domain.Enums;

namespace AgendaClinic.Domain.Entities;

/// <summary>A booked appointment (FHIR: Appointment).</summary>
public class Appointment
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Doctor.</summary>
    public int DoctorId { get; set; }
    /// <summary>Clinic where it takes place.</summary>
    public int ClinicId { get; set; }
    /// <summary>Patient.</summary>
    public int PatientId { get; set; }
    /// <summary>Procedure.</summary>
    public int ProcedureId { get; set; }
    /// <summary>Start (wall-clock time of the clinics' time zone).</summary>
    public DateTime Start { get; set; }
    /// <summary>End of the procedure itself, without buffer.</summary>
    public DateTime End { get; set; }
    /// <summary>Buffer minutes copied from the procedure when booked, so later catalog edits do not move existing bookings.</summary>
    public int BufferAfterMinutes { get; set; }
    /// <summary>In person or virtual.</summary>
    public AppointmentType Type { get; set; }
    /// <summary>Whether a reminder must be sent to the patient.</summary>
    public bool SendReminder { get; set; }
    /// <summary>Lifecycle status.</summary>
    public AppointmentStatus Status { get; set; }
    /// <summary>Optional notes.</summary>
    public string? Notes { get; set; }
    /// <summary>Optimistic concurrency token.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    /// <summary>Additional services.</summary>
    public List<AppointmentService> Services { get; set; } = new();

    /// <summary>Navigation: doctor.</summary>
    public Doctor? Doctor { get; set; }
    /// <summary>Navigation: clinic.</summary>
    public Clinic? Clinic { get; set; }
    /// <summary>Navigation: patient.</summary>
    public Patient? Patient { get; set; }
    /// <summary>Navigation: procedure.</summary>
    public Procedure? Procedure { get; set; }

    /// <summary>End including the buffer: the moment the doctor is free again.</summary>
    public DateTime OccupiedEnd => End.AddMinutes(BufferAfterMinutes);

    /// <summary>Whether the appointment blocks the doctor's agenda.</summary>
    public bool IsActive => Status != AppointmentStatus.Cancelled;
}

/// <summary>Additional service attached to an appointment (e.g. anesthesia, photo record).</summary>
public class AppointmentService
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Owning appointment.</summary>
    public int AppointmentId { get; set; }
    /// <summary>Service name.</summary>
    public string Name { get; set; } = string.Empty;
}
