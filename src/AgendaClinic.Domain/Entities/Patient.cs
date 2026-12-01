namespace AgendaClinic.Domain.Entities;

/// <summary>A patient (FHIR: Patient).</summary>
public class Patient
{
    /// <summary>Identifier.</summary>
    public int Id { get; set; }
    /// <summary>Full name. Required.</summary>
    public string FullName { get; set; } = string.Empty;
    /// <summary>National ID document. Required.</summary>
    public string DocumentId { get; set; } = string.Empty;
    /// <summary>Contact phone. Required.</summary>
    public string Phone { get; set; } = string.Empty;
    /// <summary>Optional e-mail.</summary>
    public string? Email { get; set; }
    /// <summary>Clinic that registered the patient (owner of the personal data, Ley 1581 de 2012).</summary>
    public int ClinicId { get; set; }

    /// <summary>Returns the list of missing required fields (Spanish labels); empty when the patient is valid.</summary>
    public IReadOnlyList<string> GetMissingRequiredFields()
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(FullName)) missing.Add("Nombre completo");
        if (string.IsNullOrWhiteSpace(DocumentId)) missing.Add("Documento de identidad");
        if (string.IsNullOrWhiteSpace(Phone)) missing.Add("Teléfono");
        return missing;
    }
}
