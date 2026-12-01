namespace AgendaClinic.Contracts
{
    /// <summary>Whether the appointment is attended in person or remotely.</summary>
    public enum AppointmentType
    {
        /// <summary>In person.</summary>
        InPerson = 0,
        /// <summary>Virtual.</summary>
        Virtual = 1,
    }

    /// <summary>Lifecycle status of an appointment.</summary>
    public enum AppointmentStatus
    {
        /// <summary>Booked.</summary>
        Booked = 0,
        /// <summary>Cancelled.</summary>
        Cancelled = 1,
        /// <summary>Fulfilled.</summary>
        Fulfilled = 2,
    }

    /// <summary>Origin of a busy block shown without details.</summary>
    public enum BusyBlockKind
    {
        /// <summary>Appointment booked by another clinic of the network.</summary>
        OtherClinic = 0,
        /// <summary>Block imported from an external calendar (.ics).</summary>
        External = 1,
    }
}
