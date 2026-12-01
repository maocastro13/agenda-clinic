using System.Net;
using AgendaClinic.Contracts;

namespace AgendaClinic.WinForms.Services
{
    /// <summary>The API answered 409: the slot violates one or more scheduling rules.</summary>
    public class ScheduleConflictException : ApiException
    {
        /// <summary>Creates the exception from the conflict body.</summary>
        /// <param name="conflict">Body of the 409 response.</param>
        public ScheduleConflictException(ScheduleConflictResponse conflict)
            : base(HttpStatusCode.Conflict, string.IsNullOrWhiteSpace(conflict.Message) ? "El horario no está disponible." : conflict.Message)
        {
            Conflict = conflict;
        }

        /// <summary>Violations and next available start.</summary>
        public ScheduleConflictResponse Conflict { get; }
    }
}
