using AgendaClinic.Application.Abstractions;

namespace AgendaClinic.Application.Common;

/// <summary>Clock based on <see cref="TimeProvider"/> converted to the clinics' time zone (default America/Bogota).</summary>
public sealed class ClinicClock(TimeProvider timeProvider, TimeZoneInfo timeZone) : IClinicClock
{
    /// <summary>Time zone id used when none is configured.</summary>
    public const string DefaultTimeZoneId = "America/Bogota";

    /// <inheritdoc />
    public DateTime Now => TimeZoneInfo.ConvertTime(timeProvider.GetUtcNow(), timeZone).DateTime;

    /// <inheritdoc />
    public TimeZoneInfo TimeZone => timeZone;
}

/// <summary>Agenda change notifier that does nothing (used when real-time is not configured).</summary>
public sealed class NullAgendaNotifier : IAgendaNotifier
{
    /// <inheritdoc />
    public Task NotifyAsync(AgendaClinic.Contracts.AgendaChangedEvent change, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
