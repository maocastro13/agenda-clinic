using System;
using System.Globalization;
using System.Text;
using AgendaClinic.Contracts;

namespace AgendaClinic.WinForms.Presentation
{
    /// <summary>Pure text formatting for the interface (Spanish, es-CO).</summary>
    public static class AgendaFormatter
    {
        /// <summary>Culture used to display dates.</summary>
        public static readonly CultureInfo Culture = new CultureInfo("es-CO");

        /// <summary>"09:00–10:00".</summary>
        public static string FormatTimeRange(DateTime start, DateTime end)
        {
            return start.ToString("HH:mm", Culture) + "–" + end.ToString("HH:mm", Culture);
        }

        /// <summary>"09:00–10:00  Rinoplastia · Ana Gómez".</summary>
        public static string FormatAppointment(AppointmentDto appointment)
        {
            return FormatTimeRange(appointment.Start, appointment.End) + "  " + appointment.ProcedureName + " · " + appointment.PatientName;
        }

        /// <summary>"11:00–12:30  Ocupado – otra sede".</summary>
        public static string FormatBusy(BusyBlockDto block)
        {
            return FormatTimeRange(block.Start, block.End) + "  " + block.Label;
        }

        /// <summary>Long date with the first letter capitalized, e.g. "Martes, 1 de diciembre de 2026".</summary>
        public static string FormatLongDate(DateTime date)
        {
            string text = date.ToString("dddd, d 'de' MMMM 'de' yyyy", Culture);
            return char.ToUpper(text[0], Culture) + text.Substring(1);
        }

        /// <summary>"Rinoplastia (120 min + 30 min)".</summary>
        public static string FormatProcedure(ProcedureDto procedure)
        {
            return procedure.Name + " (" + procedure.DurationMinutes + " min + " + procedure.BufferAfterMinutes + " min)";
        }

        /// <summary>"09:00 – 11:00" for a slot of the given procedure.</summary>
        public static string FormatSlot(DateTime start, ProcedureDto procedure)
        {
            DateTime end = start.AddMinutes(procedure.DurationMinutes);
            return start.ToString("HH:mm", Culture) + " – " + end.ToString("HH:mm", Culture);
        }

        /// <summary>"Ana Gómez · 1020304050".</summary>
        public static string FormatPatient(PatientDto patient)
        {
            return string.IsNullOrWhiteSpace(patient.DocumentId) ? patient.FullName : patient.FullName + " · " + patient.DocumentId;
        }

        /// <summary>Spanish abbreviation of a weekday.</summary>
        public static string AbbreviateDay(DayOfWeek day)
        {
            switch (day)
            {
                case DayOfWeek.Monday: return "Lun";
                case DayOfWeek.Tuesday: return "Mar";
                case DayOfWeek.Wednesday: return "Mié";
                case DayOfWeek.Thursday: return "Jue";
                case DayOfWeek.Friday: return "Vie";
                case DayOfWeek.Saturday: return "Sáb";
                default: return "Dom";
            }
        }

        /// <summary>"Lun, Mié, Vie" from the doctor's working days.</summary>
        public static string FormatWorkingDays(DayOfWeek[] days)
        {
            if (days == null || days.Length == 0)
            {
                return "Sin horario en esta sede";
            }

            var builder = new StringBuilder();
            for (int i = 0; i < days.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(", ");
                }

                builder.Append(AbbreviateDay(days[i]));
            }

            return builder.ToString();
        }
    }
}
