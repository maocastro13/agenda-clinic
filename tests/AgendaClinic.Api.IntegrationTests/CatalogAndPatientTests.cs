using System.Net;
using AgendaClinic.Contracts;
using AgendaClinic.Infrastructure.Persistence;
using FluentAssertions;

namespace AgendaClinic.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public class CatalogAndPatientTests(AgendaApiFactory factory)
{
    [Fact]
    public async Task Doctors_CanBeFilteredByClinic_AndShowWorkingDays()
    {
        var doctors = await factory.ClientFor(DevClinicKeys.Chico).GetJsonAsync<List<DoctorDto>>($"/api/doctors?clinicId={Seed.Chico}");

        doctors!.Select(d => d.Id).Should().BeEquivalentTo(new[] { Seed.DrPerez, Seed.DrRincon });
        doctors!.Single(d => d.Id == Seed.DrPerez).WorkingDaysAtCurrentClinic
            .Should().Equal(DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday);
    }

    [Fact]
    public async Task Patients_OfOtherClinics_AreNotVisible()
    {
        var patients = await factory.ClientFor(DevClinicKeys.Salitre).GetJsonAsync<List<PatientDto>>("/api/patients");

        patients!.Should().OnlyContain(p => p.Id >= 7);
    }

    [Fact]
    public async Task CreatePatient_WithMissingData_Returns400()
    {
        var response = await factory.ClientFor(DevClinicKeys.Chico)
            .PostJsonAsync("/api/patients", new CreatePatientRequest { FullName = "Sin datos" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadAsStringAsync()).Should().Contain("Documento de identidad").And.Contain("Teléfono");
    }

    [Fact]
    public async Task CreatePatient_ThenSearch_FindsIt_AndRejectsDuplicates()
    {
        var client = factory.ClientFor(DevClinicKeys.Salitre);
        var request = new CreatePatientRequest { FullName = "Valentina Prueba", DocumentId = "1000999888", Phone = "3009998877" };

        (await client.PostJsonAsync("/api/patients", request)).StatusCode.Should().Be(HttpStatusCode.Created);
        (await client.GetJsonAsync<List<PatientDto>>("/api/patients?search=Valentina"))!.Should().ContainSingle();
        (await client.PostJsonAsync("/api/patients", request)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
