using System;

namespace AgendaClinic.Contracts
{
    /// <summary>A clinic site.</summary>
    public class ClinicDto
    {
        /// <summary>Identifier.</summary>
        public int Id { get; set; }
        /// <summary>Name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Address.</summary>
        public string Address { get; set; } = string.Empty;
        /// <summary>Brand color (#RRGGBB).</summary>
        public string Color { get; set; } = "#1E5AA8";
        /// <summary>True for the clinic that owns the API key used in the request.</summary>
        public bool IsCurrent { get; set; }
    }

    /// <summary>A doctor and the clinics where they work.</summary>
    public class DoctorDto
    {
        /// <summary>Identifier.</summary>
        public int Id { get; set; }
        /// <summary>Full name.</summary>
        public string FullName { get; set; } = string.Empty;
        /// <summary>Specialty.</summary>
        public string Specialty { get; set; } = string.Empty;
        /// <summary>Relative URL of the photo, if any.</summary>
        public string? PhotoUrl { get; set; }
        /// <summary>Clinics where the doctor has working hours.</summary>
        public int[] ClinicIds { get; set; } = Array.Empty<int>();
        /// <summary>Weekdays the doctor works at the calling clinic.</summary>
        public DayOfWeek[] WorkingDaysAtCurrentClinic { get; set; } = Array.Empty<DayOfWeek>();
        /// <summary>Relative URL of the doctor's busy-time .ics feed (with its token). Only sent to clinics where the doctor works.</summary>
        public string? BusyFeedPath { get; set; }
    }

    /// <summary>A bookable procedure.</summary>
    public class ProcedureDto
    {
        /// <summary>Identifier.</summary>
        public int Id { get; set; }
        /// <summary>Name.</summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>Duration in minutes.</summary>
        public int DurationMinutes { get; set; }
        /// <summary>Preparation or recovery minutes after the procedure.</summary>
        public int BufferAfterMinutes { get; set; }
        /// <summary>Color (#RRGGBB).</summary>
        public string Color { get; set; } = "#1E5AA8";
    }

    /// <summary>A patient of the calling clinic.</summary>
    public class PatientDto
    {
        /// <summary>Identifier.</summary>
        public int Id { get; set; }
        /// <summary>Full name.</summary>
        public string FullName { get; set; } = string.Empty;
        /// <summary>National ID document.</summary>
        public string DocumentId { get; set; } = string.Empty;
        /// <summary>Phone.</summary>
        public string Phone { get; set; } = string.Empty;
        /// <summary>E-mail (optional).</summary>
        public string? Email { get; set; }
    }

    /// <summary>Data to register a patient in the calling clinic.</summary>
    public class CreatePatientRequest
    {
        /// <summary>Full name (required).</summary>
        public string FullName { get; set; } = string.Empty;
        /// <summary>National ID document (required).</summary>
        public string DocumentId { get; set; } = string.Empty;
        /// <summary>Phone (required).</summary>
        public string Phone { get; set; } = string.Empty;
        /// <summary>E-mail (optional).</summary>
        public string? Email { get; set; }
    }
}
