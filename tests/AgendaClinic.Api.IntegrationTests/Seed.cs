namespace AgendaClinic.Api.IntegrationTests;

/// <summary>Ids from the catalog seed (see Infrastructure/Persistence/SeedData.cs).</summary>
internal static class Seed
{
    public const int Chico = 1, Usaquen = 2, Salitre = 3;

    /// <summary>Shared: Chicó Mon/Wed/Fri 08–13, Usaquén Mon/Wed/Fri 14–18 and Tue/Thu 08–12. Has a Manual external link.</summary>
    public const int DrPerez = 1;
    /// <summary>Shared: Chicó Tue/Thu 08–17, Salitre Mon/Wed/Fri/Sat 08–12.</summary>
    public const int DrRincon = 2;
    /// <summary>Usaquén Mon–Fri 08–17.</summary>
    public const int DrTorres = 3;
    /// <summary>Salitre Mon–Fri 09–18.</summary>
    public const int DrMora = 4;

    /// <summary>30 min + 10 buffer.</summary>
    public const int Consultation = 1;
    /// <summary>45 min + 15 buffer.</summary>
    public const int Filler = 3;
    /// <summary>180 min + 60 buffer.</summary>
    public const int Rhinoplasty = 4;

    public const int ChicoPatient1 = 1, ChicoPatient2 = 2, UsaquenPatient = 4, SalitrePatient = 7;

    public static DateTime Dec(int day, int hour, int minute = 0) => new(2026, 12, day, hour, minute, 0);
}
