using Microsoft.Data.Sqlite;
using HelpAPI.Data;
using HelpAPI.Models;

namespace HelpAPI.Services
{
    public class GirlService
    {
        private readonly VasiConnection _databaseConnection;
        private readonly ServiceTrapeziwn _tableService;

        public GirlService(
            VasiConnection databaseConnection,
            ServiceTrapeziwn tableService)
        {
            _databaseConnection = databaseConnection;
            _tableService = tableService;
        }

        public async Task<List<Columnfo>> GetColumnsAsync(
            string tableName,
            CancellationToken cancellationToken = default)
        {
            if (!await _tableService.TableExistsAsync(
                tableName, cancellationToken))
            {
                throw new KeyNotFoundException(
                    $"Table '{tableName}' was not found.");
            }

            await using var connection =
                await _databaseConnection.OpenConnectionAsync(cancellationToken);

            string escapedTable =
                tableName.Replace("\"", "\"\"");

            string sql =
                $"PRAGMA table_info(\"{escapedTable}\")";

            await using var command =
                new SqliteCommand(sql, connection);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            var columns = new List<Columnfo>();

            while (await reader.ReadAsync(cancellationToken))
            {
                columns.Add(new Columnfo
                {
                    ColumnId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    IsPrimaryKey = reader.GetInt32(5) > 0
                });
            }

            return columns;
        }
    }
}