using AgendaClinic.Domain.Entities;
using FluentAssertions;

namespace AgendaClinic.Domain.Tests;

public class PatientTests
{
    [Fact]
    public void CompletePatient_HasNoMissingFields()
    {
        var patient = new Patient { FullName = "Ana Gómez", DocumentId = "52123456", Phone = "3001234567" };

        patient.GetMissingRequiredFields().Should().BeEmpty();
    }

    [Fact]
    public void BlankPatient_ReportsEveryRequiredField()
    {
        var patient = new Patient { FullName = " ", DocumentId = "", Phone = "" };

        patient.GetMissingRequiredFields().Should().Equal("Nombre completo", "Documento de identidad", "Teléfono");
    }
}
