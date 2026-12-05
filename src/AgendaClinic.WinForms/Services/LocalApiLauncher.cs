using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AgendaClinic.WinForms.Services
{
    /// <summary>
    /// Starts the API of this same source tree when the client runs on a developer or evaluator machine and the
    /// API is not running yet (for example when only the client is started from Visual Studio).
    /// </summary>
    public static class LocalApiLauncher
    {
        private const string ProjectRelativePath = @"src\AgendaClinic.Api\AgendaClinic.Api.csproj";

        /// <summary>Path of the API project, or null when the URL is not local or the source tree is not found.</summary>
        public static string FindProject(string baseUrl)
        {
            Uri uri;
            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out uri) || !uri.IsLoopback)
            {
                return null;
            }

            var folder = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (folder != null)
            {
                string candidate = Path.Combine(folder.FullName, ProjectRelativePath);
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                folder = folder.Parent;
            }

            return null;
        }

        /// <summary>Opens a minimized console that runs the API with <c>dotnet run</c>; it stays open to show errors.</summary>
        public static void Start(string projectPath, string baseUrl)
        {
            string url = new Uri(baseUrl).GetLeftPart(UriPartial.Authority);
            Process.Start(new ProcessStartInfo
            {
                FileName = "cmd.exe",
                Arguments = "/k title AgendaClinic API && dotnet run --project \"" + projectPath + "\" --launch-profile http -- --urls " + url,
                WorkingDirectory = Path.GetDirectoryName(projectPath),
                UseShellExecute = true,
                WindowStyle = ProcessWindowStyle.Minimized,
            });
        }

        /// <summary>Waits until the API answers any HTTP request, or the time runs out.</summary>
        public static async Task<bool> WaitUntilReachableAsync(string baseUrl, TimeSpan timeout, CancellationToken ct)
        {
            var watch = Stopwatch.StartNew();
            using (var http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) })
            {
                while (watch.Elapsed < timeout)
                {
                    try
                    {
                        using (await http.GetAsync(new Uri(new Uri(baseUrl), "openapi/v1.json"), ct).ConfigureAwait(true))
                        {
                            return true;
                        }
                    }
                    catch (HttpRequestException)
                    {
                    }
                    catch (OperationCanceledException) when (!ct.IsCancellationRequested)
                    {
                    }

                    await Task.Delay(1000, ct).ConfigureAwait(true);
                }
            }

            return false;
        }
    }
}
