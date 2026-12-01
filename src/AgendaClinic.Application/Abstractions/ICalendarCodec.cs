namespace AgendaClinic.Application.Abstractions;

/// <summary>A busy interval read from or written to an iCalendar feed, in the clinics' local time.</summary>
/// <param name="Uid">iCalendar UID (stable across re-imports).</param>
/// <param name="Start">Start (local wall-clock time).</param>
/// <param name="End">End (local wall-clock time).</param>
public sealed record CalendarBusyEvent(string Uid, DateTime Start, DateTime End);

/// <summary>Reads and writes iCalendar (RFC 5545) data. Implemented with Ical.Net in Infrastructure.</summary>
public interface ICalendarCodec
{
    /// <summary>Writes a feed of anonymous busy events (summary "Ocupado", no patient data).</summary>
    /// <param name="calendarName">Display name of the calendar.</param>
    /// <param name="events">Busy intervals in local time.</param>
    string WriteBusyFeed(string calendarName, IEnumerable<CalendarBusyEvent> events);

    /// <summary>
    /// Parses an iCalendar document and returns the busy intervals between <paramref name="from"/> and
    /// <paramref name="to"/> (local time), expanding recurrences and skipping cancelled or transparent events.
    /// </summary>
    /// <exception cref="FormatException">The content is not valid iCalendar data.</exception>
    IReadOnlyList<CalendarBusyEvent> ReadBusyEvents(string content, DateTime from, DateTime to);
}
