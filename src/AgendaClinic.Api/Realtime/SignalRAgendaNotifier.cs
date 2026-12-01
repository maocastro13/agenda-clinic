using AgendaClinic.Application.Abstractions;
using AgendaClinic.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace AgendaClinic.Api.Realtime;

/// <summary>
/// Publishes agenda changes to the doctor's group and to the clinic that made the change. A failure to notify
/// never fails the booking: clients also poll as a fallback.
/// </summary>
public sealed class SignalRAgendaNotifier(IHubContext<AgendaHub> hub, ILogger<SignalRAgendaNotifier> logger) : IAgendaNotifier
{
    /// <inheritdoc />
    public async Task NotifyAsync(AgendaChangedEvent change, CancellationToken cancellationToken = default)
    {
        try
        {
            var groups = new[] { AgendaHub.DoctorGroup(change.DoctorId), AgendaHub.ClinicGroup(change.ClinicId) };
            await hub.Clients.Groups(groups).SendAsync(AgendaHubContract.AgendaChanged, change, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogWarning(ex, "Could not publish agenda change {Kind} of appointment {AppointmentId}.", change.Kind, change.AppointmentId);
        }
    }
}
