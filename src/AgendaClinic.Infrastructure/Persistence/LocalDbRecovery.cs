using Microsoft.Data.SqlClient;

namespace AgendaClinic.Infrastructure.Persistence;

/// <summary>
/// Recovers from a common LocalDB situation: the instance was recreated (for example after installing or updating
/// Visual Studio) and forgot the database, but its files are still in the user's profile folder, so
/// <c>CREATE DATABASE</c> fails with error 5170. The existing files are attached again; nothing is deleted.
/// </summary>
internal static class LocalDbRecovery
{
    private const int FileAlreadyExists = 5170;

    /// <summary>True when the failure is the orphaned-files case on a LocalDB server.</summary>
    public static bool CanRecover(SqlException exception, string? connectionString) =>
        connectionString is not null &&
        new SqlConnectionStringBuilder(connectionString).DataSource.StartsWith("(localdb)", StringComparison.OrdinalIgnoreCase) &&
        exception.Errors.Cast<SqlError>().Any(e => e.Number == FileAlreadyExists);

    /// <summary>Attaches the files left in the user's profile folder under the database name of the connection string.</summary>
    public static async Task AttachExistingFilesAsync(string connectionString, CancellationToken cancellationToken)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var name = builder.InitialCatalog;
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var data = Path.Combine(folder, $"{name}.mdf");
        var log = Path.Combine(folder, $"{name}_log.ldf");

        var files = $"(FILENAME = N'{Escape(data)}')";
        if (File.Exists(log))
        {
            files += $", (FILENAME = N'{Escape(log)}')";
        }

        builder.InitialCatalog = "master";
        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        await using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE [{name.Replace("]", "]]")}] ON {files} FOR ATTACH;";
        await command.ExecuteNonQueryAsync(cancellationToken);

        // Forget the failed logins cached for the database that did not exist a moment ago.
        SqlConnection.ClearAllPools();
    }

    private static string Escape(string value) => value.Replace("'", "''");
}
