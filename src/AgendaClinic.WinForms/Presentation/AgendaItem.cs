using System;
using System.Drawing;
using AgendaClinic.Contracts;

namespace AgendaClinic.WinForms.Presentation
{
    /// <summary>Entry of the agenda list: an own appointment or an anonymous busy block.</summary>
    public sealed class AgendaItem
    {
        private AgendaItem()
        {
        }

        /// <summary>Appointment with detail, or null for busy blocks.</summary>
        public AppointmentDto Appointment { get; private set; }

        /// <summary>Busy block, or null for own appointments.</summary>
        public BusyBlockDto Busy { get; private set; }

        /// <summary>True when it is an anonymous busy block.</summary>
        public bool IsBusy
        {
            get { return Busy != null; }
        }

        /// <summary>Start.</summary>
        public DateTime Start { get; private set; }

        /// <summary>End.</summary>
        public DateTime End { get; private set; }

        /// <summary>Procedure color for appointments; gray for busy blocks.</summary>
        public Color Color { get; private set; }

        /// <summary>Wraps an own appointment.</summary>
        public static AgendaItem FromAppointment(AppointmentDto appointment)
        {
            return new AgendaItem
            {
                Appointment = appointment,
                Start = appointment.Start,
                End = appointment.End,
                Color = ColorHelper.FromHex(appointment.ProcedureColor),
            };
        }

        /// <summary>Wraps a busy block.</summary>
        public static AgendaItem FromBusy(BusyBlockDto block)
        {
            return new AgendaItem { Busy = block, Start = block.Start, End = block.End, Color = ColorHelper.BusyGray };
        }

        /// <summary>List text.</summary>
        public override string ToString()
        {
            return IsBusy ? AgendaFormatter.FormatBusy(Busy) : AgendaFormatter.FormatAppointment(Appointment);
        }
    }
}
