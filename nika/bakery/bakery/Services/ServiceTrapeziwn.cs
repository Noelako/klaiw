using Microsoft.Data.Sqlite;
using bakery.Data;
using bakery.Models;

namespace bakery.Services
{
    public class ServiceTrapeziwn
    {
        private readonly VasiConnection _databaseConnection;

        public ServiceTrapeziwn(VasiConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        public async Task<List<TrapezInfo>> GetAllTablesAsync(CancellationToken cancellationToken = default)
        {
            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            const string sql = @"
                SELECT name
                FROM sqlite_master
                WHERE type = 'table'
                  AND name NOT LIKE 'sqlite_%'
                ORDER BY name";

            await using var command = new SqliteCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var tables = new List<TrapezInfo>();

            while (await reader.ReadAsync(cancellationToken))
            {
                tables.Add(new TrapezInfo { Name = reader.GetString(0) });
            }

            return tables;
        }

        public async Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken = default)
        {
            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            const string sql = @"
                SELECT COUNT(*) FROM sqlite_master
                WHERE type = 'table' AND name = @name AND name NOT LIKE 'sqlite_%'";

            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@name", tableName);
            var result = await command.ExecuteScalarAsync(cancellationToken);
            return Convert.ToInt64(result) > 0;
        }

        public static string QuoteIdentifier(string identifier) =>
            "\"" + identifier.Replace("\"", "\"\"") + "\"";
    }
}
