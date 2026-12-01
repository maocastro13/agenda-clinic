using System.Net;
using AgendaClinic.Contracts;
using AgendaClinic.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using static AgendaClinic.Api.IntegrationTests.Seed;

namespace AgendaClinic.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public class AgendaHubTests(AgendaApiFactory factory)
{
    private HubConnection Connect(string? clinicKey) =>
        new HubConnectionBuilder()
            .WithUrl(new Uri(factory.Server.BaseAddress, AgendaHubContract.Route), options =>
            {
                options.Transports = HttpTransportType.LongPolling; // TestServer has no real sockets.
                options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
                if (clinicKey is not null)
                {
                    options.Headers[ApiConventions.ClinicKeyHeader] = clinicKey;
                }
            })
            .AddJsonProtocol(o => o.PayloadSerializerOptions = AgendaApiFactory.Json)
            .Build();

    [Fact]
    public async Task BookingInOneClinic_IsPushedToAnotherClinicSubscribedToTheDoctor()
    {
        await using var usaquen = Connect(DevClinicKeys.Usaquen);
        var received = new TaskCompletionSource<AgendaChangedEvent>(TaskCreationOptions.RunContinuationsAsynchronously);
        usaquen.On<AgendaChangedEvent>(AgendaHubContract.AgendaChanged, e => received.TrySetResult(e));
        await usaquen.StartAsync();
        await usaquen.InvokeAsync(AgendaHubContract.SubscribeDoctor, DrRincon);

        var response = await factory.ClientFor(DevClinicKeys.Chico).PostJsonAsync("/api/appointments", new CreateAppointmentRequest
        {
            DoctorId = DrRincon,
            PatientId = ChicoPatient1,
            ProcedureId = Consultation,
            Start = Dec(17, 9),
        });
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var change = await received.Task.WaitAsync(TimeSpan.FromSeconds(10));
        change.Kind.Should().Be(AgendaChangeKind.Created);
        change.DoctorId.Should().Be(DrRincon);
        change.ClinicId.Should().Be(Chico);
        change.Start.Should().Be(Dec(17, 9));
        change.End.Should().Be(Dec(17, 9, 40), "the event carries the occupied time (30 min + 10 min buffer)");
    }

    [Fact]
    public async Task Connection_WithoutClinicKey_IsRejected()
    {
        await using var anonymous = Connect(clinicKey: null);

        var act = () => anonymous.StartAsync();

        (await act.Should().ThrowAsync<HttpRequestException>()).Which.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
