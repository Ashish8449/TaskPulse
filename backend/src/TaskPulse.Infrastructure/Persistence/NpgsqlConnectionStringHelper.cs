using Npgsql;

namespace TaskPulse.Infrastructure.Persistence;

/// <summary>
/// Hosts like Render, Heroku, Railway, and Supabase hand out Postgres connection info as a
/// "postgres://user:pass@host:port/db" URI, which Npgsql's connection string parser rejects
/// outright. This converts that URI form into the key=value format Npgsql expects, and passes
/// through anything that's already in that format (e.g. local appsettings.json / docker-compose).
/// </summary>
public static class NpgsqlConnectionStringHelper
{
    public static string Normalize(string raw)
    {
        if (!raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            && !raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return raw;
        }

        var uri = new Uri(raw);
        var userInfoParts = uri.UserInfo.Split(':', 2);
        var username = Uri.UnescapeDataString(userInfoParts[0]);
        var password = userInfoParts.Length > 1 ? Uri.UnescapeDataString(userInfoParts[1]) : string.Empty;

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port == -1 ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = username,
            Password = password,
            SslMode = SslMode.Prefer,
        };

        return builder.ConnectionString;
    }
}
