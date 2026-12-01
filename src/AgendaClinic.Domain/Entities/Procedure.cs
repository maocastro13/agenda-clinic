namespace AgendaClinic.Domain.Entities;

/// <summary>A bookable procedure with its duration and the buffer that follows it (FHIR: HealthcareService).</summary>
public class Procedure
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Duration in minutes.</summary>
    public int DurationMinutes { get; set; }
    /// <summary>Preparation or recovery minutes after the procedure during which the doctor stays busy.</summary>
    public int BufferAfterMinutes { get; set; }
    /// <summary>Color in hex (#RRGGBB) used by the client.</summary>
    public string Color { get; set; } = "#1E5AA8";

    /// <summary>Duration as a <see cref="TimeSpan"/>.</summary>
    public TimeSpan Duration => TimeSpan.FromMinutes(DurationMinutes);
    /// <summary>Buffer as a <see cref="TimeSpan"/>.</summary>
    public TimeSpan BufferAfter => TimeSpan.FromMinutes(BufferAfterMinutes);
}
