using System.Net;
using AgendaClinic.Contracts;
using AgendaClinic.Infrastructure.Persistence;
using FluentAssertions;

namespace AgendaClinic.Api.IntegrationTests;

[Collection(ApiCollection.Name)]
public class AuthenticationTests(AgendaApiFactory factory)
{
    [Fact]
    public async Task MissingKey_Returns401()
    {
        var response = await factory.CreateClient().GetAsync("/api/clinics");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task InvalidKey_Returns401()
    {
        var response = await factory.ClientFor("not-a-key").GetAsync("/api/clinics");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task ValidKey_IdentifiesTheCallingClinic()
    {
        var clinics = await factory.ClientFor(DevClinicKeys.Usaquen).GetJsonAsync<List<ClinicDto>>("/api/clinics");

        clinics.Should().HaveCount(3);
        clinics!.Single(c => c.IsCurrent).Id.Should().Be(Seed.Usaquen);
    }

    [Fact]
    public async Task OpenApiDocument_IsPublic()
    {
        var response = await factory.CreateClient().GetAsync("/openapi/v1.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Contain(ApiConventions.ClinicKeyHeader);
    }
}
