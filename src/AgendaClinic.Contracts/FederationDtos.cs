using System;

namespace AgendaClinic.Contracts
{
    /// <summary>Kind of change to replicate by hand in an external clinic.</summary>
    public enum ReplicationActionKind
    {
        /// <summary>Block the time of a new appointment.</summary>
        Create = 0,
        /// <summary>Move an existing block.</summary>
        Move = 1,
        /// <summary>Release a block.</summary>
        Cancel = 2,
    }

    /// <summary>Manual replication pending in an external clinic's system. It never carries patient data.</summary>
    public class ReplicationTaskDto
    {
        /// <summary>Identifier.</summary>
        public int Id { get; set; }
        /// <summary>Appointment that originated the task.</summary>
        public int AppointmentId { get; set; }
        /// <summary>External clinic where the change must be replicated.</summary>
        public string TargetExternalClinic { get; set; } = string.Empty;
        /// <summary>Kind of change.</summary>
        public ReplicationActionKind Action { get; set; }
        /// <summary>Ready-to-copy text in Spanish.</summary>
        public string Payload { get; set; } = string.Empty;
        /// <summary>When the task was generated.</summary>
        public DateTime CreatedAt { get; set; }
        /// <summary>Whether it was already replicated.</summary>
        public bool Done { get; set; }
        /// <summary>When it was marked as done.</summary>
        public DateTime? DoneAt { get; set; }
    }

    /// <summary>Marks a replication task as done or pending.</summary>
    public class SetReplicationDoneRequest
    {
        /// <summary>True when the change was replicated in the external system.</summary>
        public bool Done { get; set; }
    }

    /// <summary>iCalendar content to import as external blocks of a doctor.</summary>
    public class ImportIcsRequest
    {
        /// <summary>Where the calendar comes from (file name, URL or clinic name). Re-importing the same source replaces its blocks.</summary>
        public string Source { get; set; } = string.Empty;
        /// <summary>The .ics text.</summary>
        public string Content { get; set; } = string.Empty;
    }

    /// <summary>Outcome of an iCalendar import.</summary>
    public class ImportIcsResult
    {
        /// <summary>Busy blocks created from the calendar (next 180 days).</summary>
        public int Imported { get; set; }
        /// <summary>Previous blocks of the same source that were replaced.</summary>
        public int Replaced { get; set; }
    }
}
