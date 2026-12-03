using Microsoft.Data.Sqlite;
using bakery.Data;
using bakery.Models;

namespace bakery.Services
{
    public class GirlService
    {
        private readonly VasiConnection _databaseConnection;
        private readonly ServiceTrapeziwn _tableService;

        public GirlService(VasiConnection databaseConnection, ServiceTrapeziwn tableService)
        {
            _databaseConnection = databaseConnection;
            _tableService = tableService;
        }

        public async Task<List<Columnfo>> GetColumnsAsync(string tableName, CancellationToken cancellationToken = default)
        {
            if (!await _tableService.TableExistsAsync(tableName, cancellationToken))
                throw new KeyNotFoundException($"Table '{tableName}' was not found.");

            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            string sql = $"PRAGMA table_info({ServiceTrapeziwn.QuoteIdentifier(tableName)})";
            await using var command = new SqliteCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var columns = new List<Columnfo>();

            while (await reader.ReadAsync(cancellationToken))
            {
                columns.Add(new Columnfo
                {
                    ColumnId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Type = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    IsNullable = reader.GetInt32(3) == 0,
                    IsPrimaryKey = reader.GetInt32(5) > 0
                });
            }

            return columns;
        }

        public async Task<string> GetPrimaryKeyAsync(string tableName, CancellationToken cancellationToken = default)
        {
            var columns = await GetColumnsAsync(tableName, cancellationToken);
            return columns.FirstOrDefault(c => c.IsPrimaryKey)?.Name
                ?? throw new InvalidOperationException($"Table '{tableName}' has no primary key.");
        }
    }
}
