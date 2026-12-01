using AgendaClinic.Application.Abstractions;
using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;

namespace AgendaClinic.Infrastructure.Calendar;

/// <summary>iCalendar codec based on Ical.Net. Local times are converted with the clinics' time zone.</summary>
public sealed class IcalNetCalendarCodec(TimeZoneInfo clinicTimeZone) : ICalendarCodec
{
    private const string ProductId = "-//AgendaClinic//Busy feed//ES";

    /// <inheritdoc />
    public string WriteBusyFeed(string calendarName, IEnumerable<CalendarBusyEvent> events)
    {
        var calendar = new Ical.Net.Calendar { ProductId = ProductId };
        calendar.AddProperty("X-WR-CALNAME", calendarName);
        calendar.AddProperty("X-PUBLISHED-TTL", "PT15M");

        foreach (var busy in events)
        {
            calendar.Events.Add(new CalendarEvent
            {
                Uid = busy.Uid,
                Summary = "Ocupado",
                DtStart = new CalDateTime(ToUtc(busy.Start), "UTC"),
                DtEnd = new CalDateTime(ToUtc(busy.End), "UTC"),
                Transparency = TransparencyType.Opaque,
            });
        }

        return new CalendarSerializer().SerializeToString(calendar) ?? string.Empty;
    }

    /// <inheritdoc />
    public IReadOnlyList<CalendarBusyEvent> ReadBusyEvents(string content, DateTime from, DateTime to)
    {
        Ical.Net.Calendar? calendar;
        try
        {
            calendar = Ical.Net.Calendar.Load(content);
        }
        catch (Exception ex)
        {
            throw new FormatException("El archivo no tiene un formato iCalendar válido.", ex);
        }

        if (calendar is null)
        {
            throw new FormatException("El archivo no contiene un calendario.");
        }

        var result = new List<CalendarBusyEvent>();
        var windowStart = new CalDateTime(ToUtc(from), "UTC");
        var windowEnd = ToUtc(to);

        foreach (var calendarEvent in calendar.Events)
        {
            if (string.Equals(calendarEvent.Status, "CANCELLED", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(calendarEvent.Transparency, TransparencyType.Transparent, StringComparison.OrdinalIgnoreCase) ||
                calendarEvent.DtStart is null)
            {
                continue;
            }

            var uid = string.IsNullOrWhiteSpace(calendarEvent.Uid) ? Guid.NewGuid().ToString("N") : calendarEvent.Uid;
            foreach (var occurrence in calendarEvent.GetOccurrences(windowStart))
            {
                var startUtc = occurrence.Period.StartTime.AsUtc;
                if (startUtc >= windowEnd)
                {
                    break;
                }

                var endUtc = occurrence.Period.EffectiveEndTime?.AsUtc ?? startUtc.AddDays(1);
                var start = ToLocal(startUtc);
                result.Add(new CalendarBusyEvent($"{uid}|{start:yyyyMMddTHHmm}", start, ToLocal(endUtc)));
            }
        }

        return result;
    }

    private DateTime ToUtc(DateTime local) =>
        TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(local, DateTimeKind.Unspecified), clinicTimeZone);

    private DateTime ToLocal(DateTime utc) =>
        DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), clinicTimeZone), DateTimeKind.Unspecified);
}
