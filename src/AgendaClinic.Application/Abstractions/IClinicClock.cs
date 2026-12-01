using AgendaClinic.Contracts;

namespace AgendaClinic.Application.Abstractions;

/// <summary>Current wall-clock time in the clinics' time zone.</summary>
public interface IClinicClock
{
    /// <summary>Now, as local time of the clinics (no offset).</summary>
    DateTime Now { get; }

    /// <summary>Time zone of the clinics.</summary>
    TimeZoneInfo TimeZone { get; }
}

/// <summary>Publishes agenda changes to connected clients (SignalR in the API).</summary>
public interface IAgendaNotifier
{
    /// <summary>Publishes a change. Must not throw if nobody is listening.</summary>
    Task NotifyAsync(AgendaChangedEvent change, CancellationToken cancellationToken = default);
}
