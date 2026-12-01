using System.Net;
using AgendaClinic.Contracts;
using AgendaClinic.Infrastructure.Persistence;
using FluentAssertions;
using static AgendaClinic.Api.IntegrationTests.Seed;

namespace AgendaClinic.Api.IntegrationTests;

/// <summary>Federated agenda: .ics export/import and the manual replication queue.</summary>
[Collection(ApiCollection.Name)]
public class FederationTests(AgendaApiFactory factory)
{
    private static CreateAppointmentRequest Booking(int doctorId, int patientId, DateTime start) => new()
    {
        DoctorId = doctorId,
        PatientId = patientId,
        ProcedureId = Consultation,
        Start = start,
    };

    private async Task<string> FeedPathAsync(HttpClient client, int doctorId) =>
        (await client.GetJsonAsync<List<DoctorDto>>("/api/doctors"))!.Single(d => d.Id == doctorId).BusyFeedPath!;

    [Fact]
    public async Task BusyFeed_ExportsAnonymousBusyTime_AndRequiresTheToken()
    {
        var chico = factory.ClientFor(DevClinicKeys.Chico);
        var appointment = await (await chico.PostJsonAsync("/api/appointments", Booking(DrPerez, ChicoPatient1, Dec(16, 9)))).ReadAsync<AppointmentDto>();
        var path = await FeedPathAsync(chico, DrPerez);

        var anonymous = factory.CreateClient();
        var response = await anonymous.GetAsync("/" + path);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/calendar");
        var ics = await response.Content.ReadAsStringAsync();
        ics.Should().Contain("BEGIN:VCALENDAR").And.Contain("SUMMARY:Ocupado").And.Contain($"appointment-{appointment.Id}@agendaclinic");
        ics.Should().NotContain(appointment.PatientName, "the feed must never expose patient data");
        ics.Should().Contain("DTSTART:20261216T140000Z", "09:00 in Bogotá is 14:00 UTC");

        (await anonymous.GetAsync($"/api/doctors/{DrPerez}/busy.ics?token=wrong")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task BusyFeedPath_IsOnlySentToClinicsWhereTheDoctorWorks()
    {
        var salitreDoctors = await factory.ClientFor(DevClinicKeys.Salitre).GetJsonAsync<List<DoctorDto>>("/api/doctors");

        salitreDoctors!.Single(d => d.Id == DrPerez).BusyFeedPath.Should().BeNull();
        salitreDoctors!.Single(d => d.Id == DrMora).BusyFeedPath.Should().NotBeNull();
    }

    [Fact]
    public async Task ImportedBlock_PreventsBooking_AndReimportReplacesTheSource()
    {
        var chico = factory.ClientFor(DevClinicKeys.Chico);
        const string ics = """
            BEGIN:VCALENDAR
            VERSION:2.0
            PRODID:-//Test//Dermacenter//ES
            BEGIN:VEVENT
            UID:derma-1
            DTSTAMP:20261201T120000Z
            DTSTART:20261222T150000Z
            DTEND:20261222T160000Z
            SUMMARY:Consulta privada
            END:VEVENT
            BEGIN:VEVENT
            UID:derma-free
            DTSTAMP:20261201T120000Z
            DTSTART:20261222T180000Z
            DTEND:20261222T190000Z
            TRANSP:TRANSPARENT
            SUMMARY:Disponible
            END:VEVENT
            END:VCALENDAR
            """;
        var request = new ImportIcsRequest { Source = "Dermacenter 127", Content = ics };

        var first = await (await chico.PostJsonAsync($"/api/doctors/{DrRincon}/external-blocks/import", request)).ReadAsync<ImportIcsResult>();
        first.Imported.Should().Be(1, "transparent (free) events do not block the agenda");

        var conflict = await chico.PostJsonAsync("/api/appointments", Booking(DrRincon, ChicoPatient1, Dec(22, 10, 15)));
        conflict.StatusCode.Should().Be(HttpStatusCode.Conflict);
        (await conflict.ReadAsync<ScheduleConflictResponse>()).Violations.Should().Contain(v => v.Code == "ExternalBlock");

        var availability = await chico.GetJsonAsync<AvailabilityDto>($"/api/doctors/{DrRincon}/availability?date=2026-12-22&procedureId={Consultation}");
        availability!.Slots.Should().NotContain(s => s >= Dec(22, 9, 45) && s < Dec(22, 11));

        var second = await (await chico.PostJsonAsync($"/api/doctors/{DrRincon}/external-blocks/import", request)).ReadAsync<ImportIcsResult>();
        second.Should().BeEquivalentTo(new ImportIcsResult { Imported = 1, Replaced = 1 });
    }

    [Fact]
    public async Task ExportedFeed_CanBeImportedBack()
    {
        var chico = factory.ClientFor(DevClinicKeys.Chico);
        await chico.PostJsonAsync("/api/appointments", Booking(DrPerez, ChicoPatient2, Dec(18, 10)));
        var ics = await factory.CreateClient().GetStringAsync("/" + await FeedPathAsync(chico, DrPerez));

        var response = await chico.PostJsonAsync($"/api/doctors/{DrRincon}/external-blocks/import", new ImportIcsRequest { Source = "round-trip", Content = ics });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.ReadAsync<ImportIcsResult>()).Imported.Should().BeGreaterThanOrEqualTo(1);
    }

    [Fact]
    public async Task Import_RejectsInvalidContent_AndDoctorsOfOtherClinics()
    {
        var chico = factory.ClientFor(DevClinicKeys.Chico);

        (await chico.PostJsonAsync($"/api/doctors/{DrRincon}/external-blocks/import", new ImportIcsRequest { Source = "x", Content = "esto no es un calendario" }))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await chico.PostJsonAsync($"/api/doctors/{DrMora}/external-blocks/import", new ImportIcsRequest { Source = "x", Content = "BEGIN:VCALENDAR\r\nEND:VCALENDAR" }))
            .StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Booking_ForDoctorWithManualLink_QueuesAnonymousReplicationTask_ThatCanBeMarkedDone()
    {
        var chico = factory.ClientFor(DevClinicKeys.Chico);
        var appointment = await (await chico.PostJsonAsync("/api/appointments", Booking(DrPerez, ChicoPatient1, Dec(18, 8)))).ReadAsync<AppointmentDto>();

        var pending = await chico.GetJsonAsync<List<ReplicationTaskDto>>("/api/replication-tasks?pendingOnly=true");
        var task = pending!.Single(t => t.AppointmentId == appointment.Id);
        task.TargetExternalClinic.Should().Be("Clínica Estética del Country");
        task.Action.Should().Be(ReplicationActionKind.Create);
        task.Payload.Should().Contain("Pérez").And.NotContain(appointment.PatientName);

        (await factory.ClientFor(DevClinicKeys.Usaquen).PutJsonAsync($"/api/replication-tasks/{task.Id}/done", new SetReplicationDoneRequest { Done = true }))
            .StatusCode.Should().Be(HttpStatusCode.NotFound, "another clinic cannot touch this queue");

        var done = await (await chico.PutJsonAsync($"/api/replication-tasks/{task.Id}/done", new SetReplicationDoneRequest { Done = true })).ReadAsync<ReplicationTaskDto>();
        done.Done.Should().BeTrue();
        done.DoneAt.Should().NotBeNull();
        (await chico.GetJsonAsync<List<ReplicationTaskDto>>("/api/replication-tasks?pendingOnly=true"))!.Should().NotContain(t => t.Id == task.Id);
    }
}
