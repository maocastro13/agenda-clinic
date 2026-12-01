using System;
using System.Collections.Generic;

namespace AgendaClinic.Contracts
{
    /// <summary>Full detail of an appointment. Only returned to the clinic that owns it.</summary>
    public class AppointmentDto
    {
        /// <summary>Identifier.</summary>
        public int Id { get; set; }
        /// <summary>Doctor.</summary>
        public int DoctorId { get; set; }
        /// <summary>Doctor name.</summary>
        public string DoctorName { get; set; } = string.Empty;
        /// <summary>Clinic.</summary>
        public int ClinicId { get; set; }
        /// <summary>Patient.</summary>
        public int PatientId { get; set; }
        /// <summary>Patient name.</summary>
        public string PatientName { get; set; } = string.Empty;
        /// <summary>Procedure.</summary>
        public int ProcedureId { get; set; }
        /// <summary>Procedure name.</summary>
        public string ProcedureName { get; set; } = string.Empty;
        /// <summary>Procedure color (#RRGGBB).</summary>
        public string ProcedureColor { get; set; } = "#1E5AA8";
        /// <summary>Start.</summary>
        public DateTime Start { get; set; }
        /// <summary>End of the procedure.</summary>
        public DateTime End { get; set; }
        /// <summary>End including the buffer.</summary>
        public DateTime OccupiedEnd { get; set; }
        /// <summary>In person or virtual.</summary>
        public AppointmentType Type { get; set; }
        /// <summary>Whether a reminder will be sent.</summary>
        public bool SendReminder { get; set; }
        /// <summary>Status.</summary>
        public AppointmentStatus Status { get; set; }
        /// <summary>Notes.</summary>
        public string? Notes { get; set; }
        /// <summary>Additional services.</summary>
        public List<string> Services { get; set; } = new List<string>();
    }

    /// <summary>Anonymous busy time of the doctor: no patient or procedure data.</summary>
    public class BusyBlockDto
    {
        /// <summary>Doctor.</summary>
        public int DoctorId { get; set; }
        /// <summary>Start.</summary>
        public DateTime Start { get; set; }
        /// <summary>End (including buffer).</summary>
        public DateTime End { get; set; }
        /// <summary>Display label, e.g. "Ocupado – otra sede".</summary>
        public string Label { get; set; } = ApiConventions.OtherClinicBusyLabel;
        /// <summary>Origin of the block.</summary>
        public BusyBlockKind Kind { get; set; }
    }

    /// <summary>Agenda of a day as seen by the calling clinic.</summary>
    public class AgendaDto
    {
        /// <summary>Appointments of the calling clinic, with detail.</summary>
        public List<AppointmentDto> Appointments { get; set; } = new List<AppointmentDto>();
        /// <summary>Busy blocks of other clinics and external calendars, without detail.</summary>
        public List<BusyBlockDto> BusyBlocks { get; set; } = new List<BusyBlockDto>();
    }

    /// <summary>Request to book an appointment in the calling clinic.</summary>
    public class CreateAppointmentRequest
    {
        /// <summary>Doctor.</summary>
        public int DoctorId { get; set; }
        /// <summary>Patient (must belong to the calling clinic).</summary>
        public int PatientId { get; set; }
        /// <summary>Procedure.</summary>
        public int ProcedureId { get; set; }
        /// <summary>Start.</summary>
        public DateTime Start { get; set; }
        /// <summary>In person or virtual.</summary>
        public AppointmentType Type { get; set; }
        /// <summary>Whether to send a reminder.</summary>
        public bool SendReminder { get; set; }
        /// <summary>Notes.</summary>
        public string? Notes { get; set; }
        /// <summary>Additional services.</summary>
        public List<string> Services { get; set; } = new List<string>();
    }

    /// <summary>Request to move or edit an appointment. The doctor and the patient cannot change.</summary>
    public class UpdateAppointmentRequest
    {
        /// <summary>New start.</summary>
        public DateTime Start { get; set; }
        /// <summary>Procedure.</summary>
        public int ProcedureId { get; set; }
        /// <summary>In person or virtual.</summary>
        public AppointmentType Type { get; set; }
        /// <summary>Whether to send a reminder.</summary>
        public bool SendReminder { get; set; }
        /// <summary>Notes.</summary>
        public string? Notes { get; set; }
        /// <summary>Additional services.</summary>
        public List<string> Services { get; set; } = new List<string>();
    }

    /// <summary>One reason why a slot cannot be booked.</summary>
    public class ViolationDto
    {
        /// <summary>Machine-readable code (PastDate, OutsideWorkingHours, Overlap, TravelTime, ExternalBlock, InvalidRange).</summary>
        public string Code { get; set; } = string.Empty;
        /// <summary>Message in Spanish.</summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>Start of the conflicting busy time, if any.</summary>
        public DateTime? ConflictStart { get; set; }
        /// <summary>End of the conflicting busy time, if any.</summary>
        public DateTime? ConflictEnd { get; set; }
    }

    /// <summary>Body of a 409 Conflict: why the slot is not available and the next free one.</summary>
    public class ScheduleConflictResponse
    {
        /// <summary>Summary message in Spanish.</summary>
        public string Message { get; set; } = string.Empty;
        /// <summary>Every rule that failed.</summary>
        public List<ViolationDto> Violations { get; set; } = new List<ViolationDto>();
        /// <summary>Next start at which the same procedure fits, or null when none was found in the next 14 days.</summary>
        public DateTime? NextAvailableStart { get; set; }
    }

    /// <summary>Free start times of a doctor on a day.</summary>
    public class AvailabilityDto
    {
        /// <summary>Doctor.</summary>
        public int DoctorId { get; set; }
        /// <summary>Clinic.</summary>
        public int ClinicId { get; set; }
        /// <summary>Procedure.</summary>
        public int ProcedureId { get; set; }
        /// <summary>Day.</summary>
        public DateTime Date { get; set; }
        /// <summary>Bookable start times.</summary>
        public List<DateTime> Slots { get; set; } = new List<DateTime>();
    }
}
