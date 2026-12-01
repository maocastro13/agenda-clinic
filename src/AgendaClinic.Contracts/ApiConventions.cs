namespace AgendaClinic.Contracts
{
    /// <summary>Constants shared by the API and its clients.</summary>
    public static class ApiConventions
    {
        /// <summary>HTTP header carrying the clinic API key; it identifies the calling clinic.</summary>
        public const string ClinicKeyHeader = "X-Clinic-Key";

        /// <summary>Label shown instead of patient data for appointments of other clinics (Ley 1581 de 2012).</summary>
        public const string OtherClinicBusyLabel = "Ocupado – otra sede";

        /// <summary>Label shown for blocks imported from external calendars.</summary>
        public const string ExternalBusyLabel = "Ocupado – agenda externa";
    }
}
