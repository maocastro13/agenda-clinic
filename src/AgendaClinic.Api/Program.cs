using System.Text.Json.Serialization;
using AgendaClinic.Api.OpenApi;
using AgendaClinic.Api.Realtime;
using AgendaClinic.Api.Security;
using AgendaClinic.Application;
using AgendaClinic.Application.Abstractions;
using AgendaClinic.Application.Common;
using AgendaClinic.Contracts;
using AgendaClinic.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication(builder.Configuration["Clinic:TimeZone"] ?? ClinicClock.DefaultTimeZoneId);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddMemoryCache();
builder.Services.AddSignalR()
    .AddJsonProtocol(o => o.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.Replace(ServiceDescriptor.Scoped<IAgendaNotifier, SignalRAgendaNotifier>());

builder.Services
    .AddAuthentication(ClinicKeyAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, ClinicKeyAuthenticationHandler>(ClinicKeyAuthenticationHandler.SchemeName, null);
builder.Services.AddAuthorization(options =>
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<ClinicKeySecurityTransformer>());

var app = builder.Build();

if (app.Configuration.GetValue("Database:MigrateOnStartup", true))
{
    await app.Services.InitializeDatabaseAsync(app.Configuration.GetValue("Database:SeedDemoData", false));
}

app.UseExceptionHandler();
app.MapOpenApi().AllowAnonymous();
app.UseSwaggerUI(o =>
{
    o.SwaggerEndpoint("/openapi/v1.json", "AgendaClinic API v1");
    o.DocumentTitle = "AgendaClinic API";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<AgendaHub>(AgendaHubContract.Route);
app.MapGet("/", () => Results.Redirect("/swagger")).AllowAnonymous().ExcludeFromDescription();

app.Run();

/// <summary>Entry point; public so integration tests can use <c>WebApplicationFactory&lt;Program&gt;</c>.</summary>
public partial class Program;
