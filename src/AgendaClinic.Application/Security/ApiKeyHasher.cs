using System.Security.Cryptography;
using System.Text;

namespace AgendaClinic.Application.Security;

/// <summary>Hashes clinic API keys so only the hash is stored in the database.</summary>
public static class ApiKeyHasher
{
    /// <summary>Returns the lowercase hex SHA-256 of the UTF-8 key.</summary>
    public static string Hash(string apiKey) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(apiKey)));
}
