using AgendaClinic.Domain.Enums;

namespace AgendaClinic.Domain.Entities;

/// <summary>Busy time imported from an external calendar (.ics). It blocks the doctor's agenda.</summary>
public class ExternalBlock
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Doctor.</summary>
    public int DoctorId { get; set; }
    /// <summary>Start.</summary>
    public DateTime Start { get; set; }
    /// <summary>End.</summary>
    public DateTime End { get; set; }
    /// <summary>Where it came from (file name, URL or clinic name).</summary>
    public string Source { get; set; } = string.Empty;
    /// <summary>iCalendar UID of the event, used to avoid duplicates on re-import.</summary>
    public string? ExternalUid { get; set; }
}

/// <summary>Link between a doctor and an external clinic that uses another scheduling system.</summary>
public class ExternalCalendarLink
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Doctor.</summary>
    public int DoctorId { get; set; }
    /// <summary>Name of the external clinic.</summary>
    public string ExternalClinicName { get; set; } = string.Empty;
    /// <summary>Synchronization mode.</summary>
    public ExternalSyncMode Mode { get; set; }
    /// <summary>iCalendar URL to import from when <see cref="Mode"/> is <see cref="ExternalSyncMode.Ics"/>.</summary>
    public string? IcsUrl { get; set; }
}

/// <summary>Manual replication pending in an external clinic's system; keeps manual work traceable.</summary>
public class ReplicationTask
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Appointment that originated the task.</summary>
    public int AppointmentId { get; set; }
    /// <summary>External clinic where the change must be replicated.</summary>
    public string TargetExternalClinic { get; set; } = string.Empty;
    /// <summary>Kind of change.</summary>
    public ReplicationAction Action { get; set; }
    /// <summary>Ready-to-copy text (Spanish) describing the busy block, without patient data.</summary>
    public string Payload { get; set; } = string.Empty;
    /// <summary>When the task was generated.</summary>
    public DateTime CreatedAt { get; set; }
    /// <summary>Whether a receptionist already replicated it.</summary>
    public bool Done { get; set; }
    /// <summary>When it was marked as done.</summary>
    public DateTime? DoneAt { get; set; }
}
