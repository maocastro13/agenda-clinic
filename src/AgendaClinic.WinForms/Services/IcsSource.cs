using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AgendaClinic.WinForms.Services
{
    /// <summary>The .ics file or URL could not be read. The message is in Spanish.</summary>
    public class IcsSourceException : Exception
    {
        /// <summary>Creates the exception.</summary>
        /// <param name="message">Spanish message.</param>
        public IcsSourceException(string message)
            : base(message)
        {
        }
    }

    /// <summary>Reads iCalendar text from a local file or an http/https URL. The client downloads URLs (ADR-009); the server never does.</summary>
    public static class IcsSource
    {
        /// <summary>Maximum accepted size in bytes (2 MB).</summary>
        public const int MaxBytes = 2 * 1024 * 1024;

        /// <summary>Reads a local .ics file.</summary>
        /// <param name="path">File path.</param>
        public static string ReadFile(string path)
        {
            try
            {
                var info = new FileInfo(path);
                if (!info.Exists)
                {
                    throw new IcsSourceException("No se encontró el archivo seleccionado.");
                }

                if (info.Length > MaxBytes)
                {
                    throw new IcsSourceException("El archivo supera el máximo de 2 MB.");
                }

                return File.ReadAllText(path, Encoding.UTF8);
            }
            catch (IOException ex)
            {
                throw new IcsSourceException("No se pudo leer el archivo: " + ex.Message);
            }
            catch (UnauthorizedAccessException)
            {
                throw new IcsSourceException("No hay permiso para leer el archivo.");
            }
        }

        /// <summary>Downloads an .ics from an http/https URL (15 s timeout, 2 MB maximum).</summary>
        /// <param name="url">Address.</param>
        /// <param name="ct">Cancellation.</param>
        public static async Task<string> DownloadAsync(string url, CancellationToken ct)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                throw new IcsSourceException("Ingrese una dirección http o https válida.");
            }

            using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
            {
                try
                {
                    using (HttpResponseMessage response = await http.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(true))
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            throw new IcsSourceException("La dirección respondió con el error " + (int)response.StatusCode + ".");
                        }

                        long? declared = response.Content.Headers.ContentLength;
                        if (declared.HasValue && declared.Value > MaxBytes)
                        {
                            throw new IcsSourceException("El calendario supera el máximo de 2 MB.");
                        }

                        using (Stream stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(true))
                        using (var buffer = new MemoryStream())
                        {
                            var chunk = new byte[16 * 1024];
                            int read;
                            while ((read = await stream.ReadAsync(chunk, 0, chunk.Length, ct).ConfigureAwait(true)) > 0)
                            {
                                buffer.Write(chunk, 0, read);
                                if (buffer.Length > MaxBytes)
                                {
                                    throw new IcsSourceException("El calendario supera el máximo de 2 MB.");
                                }
                            }

                            return Encoding.UTF8.GetString(buffer.ToArray());
                        }
                    }
                }
                catch (HttpRequestException)
                {
                    throw new IcsSourceException("No se pudo descargar el calendario. Verifique la dirección y su conexión.");
                }
                catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                {
                    throw new IcsSourceException("La descarga del calendario tardó más de 15 segundos.");
                }
            }
        }
    }
}
