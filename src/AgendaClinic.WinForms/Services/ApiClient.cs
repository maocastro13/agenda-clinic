using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using AgendaClinic.Contracts;

namespace AgendaClinic.WinForms.Services
{
    /// <summary>Typed HTTP client for the AgendaClinic API. It only does HTTP; it has no UI.</summary>
    public sealed class ApiClient : IDisposable
    {
        private static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();
        private readonly HttpClient _http;

        /// <summary>Creates the client.</summary>
        /// <param name="baseUrl">API base URL.</param>
        /// <param name="timeoutSeconds">HTTP timeout.</param>
        public ApiClient(string baseUrl, int timeoutSeconds)
        {
            BaseUrl = baseUrl.EndsWith("/", StringComparison.Ordinal) ? baseUrl : baseUrl + "/";
            _http = new HttpClient { BaseAddress = new Uri(BaseUrl), Timeout = TimeSpan.FromSeconds(timeoutSeconds > 0 ? timeoutSeconds : 15) };
        }

        /// <summary>Base URL ending with a slash.</summary>
        public string BaseUrl { get; }

        /// <summary>Sets the clinic key sent on every request.</summary>
        /// <param name="key">API key of the clinic.</param>
        public void SetClinicKey(string key)
        {
            _http.DefaultRequestHeaders.Remove(ApiConventions.ClinicKeyHeader);
            _http.DefaultRequestHeaders.Add(ApiConventions.ClinicKeyHeader, key);
        }

        /// <summary>Lists clinics; <see cref="ClinicDto.IsCurrent"/> marks the caller.</summary>
        public Task<List<ClinicDto>> GetClinicsAsync(CancellationToken ct)
        {
            return SendAsync<List<ClinicDto>>(HttpMethod.Get, "api/clinics", null, ct);
        }

        /// <summary>Lists doctors that work at a clinic.</summary>
        public Task<List<DoctorDto>> GetDoctorsAsync(int clinicId, CancellationToken ct)
        {
            return SendAsync<List<DoctorDto>>(HttpMethod.Get, "api/doctors?clinicId=" + clinicId.ToString(CultureInfo.InvariantCulture), null, ct);
        }

        /// <summary>Lists bookable procedures.</summary>
        public Task<List<ProcedureDto>> GetProceduresAsync(CancellationToken ct)
        {
            return SendAsync<List<ProcedureDto>>(HttpMethod.Get, "api/procedures", null, ct);
        }

        /// <summary>Searches patients of the calling clinic.</summary>
        public Task<List<PatientDto>> SearchPatientsAsync(string search, CancellationToken ct)
        {
            return SendAsync<List<PatientDto>>(HttpMethod.Get, "api/patients?search=" + Uri.EscapeDataString(search ?? string.Empty), null, ct);
        }

        /// <summary>Registers a patient.</summary>
        public Task<PatientDto> CreatePatientAsync(CreatePatientRequest request, CancellationToken ct)
        {
            return SendAsync<PatientDto>(HttpMethod.Post, "api/patients", request, ct);
        }

        /// <summary>Gets the agenda of a day for a doctor.</summary>
        public Task<AgendaDto> GetAgendaAsync(DateTime date, int doctorId, bool includeBusy, CancellationToken ct)
        {
            string url = "api/appointments?date=" + FormatDate(date)
                + "&doctorId=" + doctorId.ToString(CultureInfo.InvariantCulture)
                + "&includeBusy=" + (includeBusy ? "true" : "false");
            return SendAsync<AgendaDto>(HttpMethod.Get, url, null, ct);
        }

        /// <summary>Gets the days of a month that have appointments.</summary>
        public Task<List<DateTime>> GetDaysWithAppointmentsAsync(int year, int month, int doctorId, CancellationToken ct)
        {
            string url = "api/appointments/days?year=" + year.ToString(CultureInfo.InvariantCulture)
                + "&month=" + month.ToString(CultureInfo.InvariantCulture)
                + "&doctorId=" + doctorId.ToString(CultureInfo.InvariantCulture);
            return SendAsync<List<DateTime>>(HttpMethod.Get, url, null, ct);
        }

        /// <summary>Gets one appointment.</summary>
        public Task<AppointmentDto> GetAppointmentAsync(int id, CancellationToken ct)
        {
            return SendAsync<AppointmentDto>(HttpMethod.Get, "api/appointments/" + id.ToString(CultureInfo.InvariantCulture), null, ct);
        }

        /// <summary>Books an appointment. Throws <see cref="ScheduleConflictException"/> on 409.</summary>
        public Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentRequest request, CancellationToken ct)
        {
            return SendAsync<AppointmentDto>(HttpMethod.Post, "api/appointments", request, ct);
        }

        /// <summary>Moves or edits an appointment. Throws <see cref="ScheduleConflictException"/> on 409.</summary>
        public Task<AppointmentDto> UpdateAppointmentAsync(int id, UpdateAppointmentRequest request, CancellationToken ct)
        {
            return SendAsync<AppointmentDto>(HttpMethod.Put, "api/appointments/" + id.ToString(CultureInfo.InvariantCulture), request, ct);
        }

        /// <summary>Cancels an appointment (logical cancel).</summary>
        public Task<AppointmentDto> CancelAppointmentAsync(int id, CancellationToken ct)
        {
            return SendAsync<AppointmentDto>(HttpMethod.Delete, "api/appointments/" + id.ToString(CultureInfo.InvariantCulture), null, ct);
        }

        /// <summary>Gets the free start times of a doctor on a day.</summary>
        public Task<AvailabilityDto> GetAvailabilityAsync(int doctorId, DateTime date, int procedureId, int clinicId, CancellationToken ct)
        {
            string url = "api/doctors/" + doctorId.ToString(CultureInfo.InvariantCulture)
                + "/availability?date=" + FormatDate(date)
                + "&procedureId=" + procedureId.ToString(CultureInfo.InvariantCulture)
                + "&clinicId=" + clinicId.ToString(CultureInfo.InvariantCulture);
            return SendAsync<AvailabilityDto>(HttpMethod.Get, url, null, ct);
        }

        /// <summary>Lists the manual replication tasks of the calling clinic.</summary>
        /// <param name="pendingOnly">True to return only tasks not yet done.</param>
        /// <param name="ct">Cancellation.</param>
        public Task<List<ReplicationTaskDto>> GetReplicationTasksAsync(bool pendingOnly, CancellationToken ct)
        {
            return SendAsync<List<ReplicationTaskDto>>(HttpMethod.Get, "api/replication-tasks?pendingOnly=" + (pendingOnly ? "true" : "false"), null, ct);
        }

        /// <summary>Marks a replication task as done or pending.</summary>
        /// <param name="id">Task identifier.</param>
        /// <param name="done">New state.</param>
        /// <param name="ct">Cancellation.</param>
        public Task<ReplicationTaskDto> SetReplicationDoneAsync(int id, bool done, CancellationToken ct)
        {
            return SendAsync<ReplicationTaskDto>(HttpMethod.Put, "api/replication-tasks/" + id.ToString(CultureInfo.InvariantCulture) + "/done", new SetReplicationDoneRequest { Done = done }, ct);
        }

        /// <summary>Imports iCalendar text as external blocks of a doctor.</summary>
        /// <param name="doctorId">Doctor.</param>
        /// <param name="source">Origin label; re-importing it replaces its blocks.</param>
        /// <param name="content">The .ics text.</param>
        /// <param name="ct">Cancellation.</param>
        public async Task<ImportIcsResult> ImportIcsAsync(int doctorId, string source, string content, CancellationToken ct)
        {
            string url = "api/doctors/" + doctorId.ToString(CultureInfo.InvariantCulture) + "/external-blocks/import";
            try
            {
                return await SendAsync<ImportIcsResult>(HttpMethod.Post, url, new ImportIcsRequest { Source = source, Content = content }, ct).ConfigureAwait(true);
            }
            catch (ApiException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ApiException(HttpStatusCode.NotFound, "Este médico no trabaja en esta sede; solo sus sedes pueden importar calendarios.");
            }
        }

        /// <summary>Releases the HTTP client.</summary>
        public void Dispose()
        {
            _http.Dispose();
        }

        private static string FormatDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        private static JsonSerializerOptions CreateJsonOptions()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }

        private async Task<T> SendAsync<T>(HttpMethod method, string url, object body, CancellationToken ct)
        {
            using (var request = new HttpRequestMessage(method, url))
            {
                if (body != null)
                {
                    request.Content = new StringContent(JsonSerializer.Serialize(body, JsonOptions), Encoding.UTF8, "application/json");
                }

                HttpResponseMessage response;
                try
                {
                    response = await _http.SendAsync(request, ct).ConfigureAwait(true);
                }
                catch (HttpRequestException)
                {
                    throw new ApiException(0, "No se pudo conectar con la API en " + BaseUrl + ". ¿Está en ejecución?");
                }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                {
                    throw new ApiException(HttpStatusCode.RequestTimeout, "La API en " + BaseUrl + " no respondió a tiempo. ¿Está en ejecución?");
                }

                using (response)
                {
                    string text = await response.Content.ReadAsStringAsync().ConfigureAwait(true);
                    if (response.IsSuccessStatusCode)
                    {
                        return JsonSerializer.Deserialize<T>(text, JsonOptions);
                    }

                    throw BuildException(response.StatusCode, text);
                }
            }
        }

        private static ApiException BuildException(HttpStatusCode status, string text)
        {
            switch (status)
            {
                case HttpStatusCode.Unauthorized:
                    return new ApiException(status, "La clave de la sede no es válida (401).");
                case HttpStatusCode.NotFound:
                    return new ApiException(status, "No se encontró el recurso solicitado (404).");
                case HttpStatusCode.Conflict:
                    try
                    {
                        var conflict = JsonSerializer.Deserialize<ScheduleConflictResponse>(text, JsonOptions);
                        if (conflict != null)
                        {
                            return new ScheduleConflictException(conflict);
                        }
                    }
                    catch (JsonException)
                    {
                    }

                    return new ApiException(status, "El horario entra en conflicto con otra cita (409).");
                case HttpStatusCode.BadRequest:
                    return new ApiException(status, ParseProblem(text));
                default:
                    return new ApiException(status, "La API respondió con un error " + (int)status + ".");
            }
        }

        private static string ParseProblem(string text)
        {
            var lines = new List<string>();
            string title = null;
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(text))
                {
                    JsonElement root = doc.RootElement;
                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (root.TryGetProperty("title", out JsonElement t) && t.ValueKind == JsonValueKind.String)
                        {
                            title = t.GetString();
                        }

                        if (root.TryGetProperty("errors", out JsonElement errors) && errors.ValueKind == JsonValueKind.Object)
                        {
                            foreach (JsonProperty field in errors.EnumerateObject())
                            {
                                foreach (JsonElement message in field.Value.EnumerateArray())
                                {
                                    lines.Add(message.GetString());
                                }
                            }
                        }

                        if (lines.Count == 0 && root.TryGetProperty("detail", out JsonElement d) && d.ValueKind == JsonValueKind.String)
                        {
                            lines.Add(d.GetString());
                        }
                    }
                }
            }
            catch (JsonException)
            {
            }

            if (lines.Count == 0)
            {
                return string.IsNullOrWhiteSpace(title) ? "Los datos enviados no son válidos (400)." : title;
            }

            return "Revise los datos:\n- " + string.Join("\n- ", lines);
        }
    }
}
