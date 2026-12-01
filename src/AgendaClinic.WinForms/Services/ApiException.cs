using System;
using System.Net;

namespace AgendaClinic.WinForms.Services
{
    /// <summary>Error returned by the API or raised while trying to reach it. The message is in Spanish.</summary>
    public class ApiException : Exception
    {
        /// <summary>Creates the exception.</summary>
        /// <param name="statusCode">HTTP status, or 0 when there was no response.</param>
        /// <param name="message">Spanish message for the user.</param>
        public ApiException(HttpStatusCode statusCode, string message)
            : base(message)
        {
            StatusCode = statusCode;
        }

        /// <summary>HTTP status, or 0 when there was no response (connection failure).</summary>
        public HttpStatusCode StatusCode { get; }
    }
}
