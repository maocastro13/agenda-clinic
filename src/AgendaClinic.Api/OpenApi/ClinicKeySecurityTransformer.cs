using AgendaClinic.Contracts;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AgendaClinic.Api.OpenApi;

/// <summary>Documents the <c>X-Clinic-Key</c> header so it can be entered in Swagger UI.</summary>
internal sealed class ClinicKeySecurityTransformer : IOpenApiDocumentTransformer
{
    /// <inheritdoc />
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        const string schemeId = "ClinicKey";
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[schemeId] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = ApiConventions.ClinicKeyHeader,
            Description = "Clave de la clínica. En desarrollo: chico-dev-key, usaquen-dev-key o salitre-dev-key.",
        };
        document.Security ??= new List<OpenApiSecurityRequirement>();
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(schemeId, document)] = new List<string>(),
        });
        return Task.CompletedTask;
    }
}
