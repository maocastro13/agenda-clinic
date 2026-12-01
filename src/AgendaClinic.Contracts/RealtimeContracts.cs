using System;

namespace AgendaClinic.Contracts
{
    /// <summary>Kind of change in an agenda.</summary>
    public enum AgendaChangeKind
    {
        /// <summary>Appointment booked.</summary>
        Created = 0,
        /// <summary>Appointment moved or edited.</summary>
        Updated = 1,
        /// <summary>Appointment cancelled.</summary>
        Cancelled = 2,
    }

    /// <summary>Real-time notification sent to every clinic that works with the doctor. It carries no patient data.</summary>
    public class AgendaChangedEvent
    {
        /// <summary>Kind of change.</summary>
        public AgendaChangeKind Kind { get; set; }
        /// <summary>Appointment.</summary>
        public int AppointmentId { get; set; }
        /// <summary>Doctor whose agenda changed.</summary>
        public int DoctorId { get; set; }
        /// <summary>Clinic that made the change.</summary>
        public int ClinicId { get; set; }
        /// <summary>Start of the affected appointment (new start when moved).</summary>
        public DateTime Start { get; set; }
        /// <summary>End including buffer.</summary>
        public DateTime End { get; set; }
        /// <summary>Previous start when the appointment was moved.</summary>
        public DateTime? PreviousStart { get; set; }
    }

    /// <summary>SignalR hub route and method names.</summary>
    public static class AgendaHubContract
    {
        /// <summary>Hub route.</summary>
        public const string Route = "/hubs/agenda";
        /// <summary>Server → client: an agenda changed (payload <see cref="AgendaChangedEvent"/>).</summary>
        public const string AgendaChanged = "AgendaChanged";
        /// <summary>Client → server: subscribe to a doctor's changes.</summary>
        public const string SubscribeDoctor = "SubscribeDoctor";
        /// <summary>Client → server: stop receiving a doctor's changes.</summary>
        public const string UnsubscribeDoctor = "UnsubscribeDoctor";
    }
}
