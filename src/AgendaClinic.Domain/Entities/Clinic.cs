namespace AgendaClinic.Domain.Entities;

/// <summary>A clinic site (FHIR: Location / Organization).</summary>
public class Clinic
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Display name.</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>Street address.</summary>
    public string Address { get; set; } = string.Empty;
    /// <summary>SHA-256 hash (hex) of the clinic API key sent in <c>X-Clinic-Key</c>.</summary>
    public string ApiKeyHash { get; set; } = string.Empty;
    /// <summary>Brand color in hex (#RRGGBB) used by the client.</summary>
    public string Color { get; set; } = "#1E5AA8";
}

/// <summary>Travel time a doctor needs to go from one clinic to another.</summary>
public class ClinicTravelTime
{
    /// <summary>Origin clinic.</summary>
    public int FromClinicId { get; set; }
    /// <summary>Destination clinic.</summary>
    public int ToClinicId { get; set; }
    /// <summary>Minutes required to travel.</summary>
    public int Minutes { get; set; }
}
