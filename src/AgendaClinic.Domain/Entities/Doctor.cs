namespace AgendaClinic.Domain.Entities;

/// <summary>A doctor (FHIR: Practitioner). Availability belongs to the doctor, not to a clinic.</summary>
public class Doctor
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Full name.</summary>
    public string FullName { get; set; } = string.Empty;
    /// <summary>Medical specialty.</summary>
    public string Specialty { get; set; } = string.Empty;
    /// <summary>Relative path or URL of the doctor's photo.</summary>
    public string? PhotoUrl { get; set; }
    /// <summary>Secret token that protects the public busy-time iCalendar feed.</summary>
    public string IcsToken { get; set; } = string.Empty;
    /// <summary>Working hours per clinic.</summary>
    public List<DoctorClinicSchedule> Schedules { get; set; } = new();
}

/// <summary>Working hours of a doctor at a clinic on a given weekday (FHIR: Schedule).</summary>
public class DoctorClinicSchedule
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Doctor.</summary>
    public int DoctorId { get; set; }
    /// <summary>Clinic where the doctor works during this shift.</summary>
    public int ClinicId { get; set; }
    /// <summary>Weekday of the shift.</summary>
    public DayOfWeek DayOfWeek { get; set; }
    /// <summary>Shift start (wall-clock time).</summary>
    public TimeSpan Start { get; set; }
    /// <summary>Shift end (wall-clock time).</summary>
    public TimeSpan End { get; set; }
}
