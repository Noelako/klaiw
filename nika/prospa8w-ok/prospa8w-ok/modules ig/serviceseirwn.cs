using Microsoft.Data.Sqlite;
using HelpAPI.Data;
using HelpAPI.Models;

namespace HelpAPI.Services
{
    public class ServiceSeirwn
    {
        private readonly VasiConnection _databaseConnection;
        private readonly ServiceTrapeziwn _tableService;

        public ServiceSeirwn(
            VasiConnection databaseConnection,
            ServiceTrapeziwn tableService)
        {
            _databaseConnection = databaseConnection;
            _tableService = tableService;
        }

        public async Task<Trapezata> GetRowsFromTableAsync(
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
                $"SELECT * FROM \"{escapedTable}\"";

            await using var command =
                new SqliteCommand(sql, connection);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            var rows =
                new List<Dictionary<string, object?>>();

            while (await reader.ReadAsync(cancellationToken))
            {
                var row =
                    new Dictionary<string, object?>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    string columnName = reader.GetName(i);

                    object? value = reader.IsDBNull(i)
                        ? null
                        : reader.GetValue(i);

                    row[columnName] = value;
                }

                rows.Add(row);
            }

            return new Trapezata
            {
                Table = tableName,
                TotalRows = rows.Count,
                Data = rows
            };
        }

        public async Task<long> GetRowCountAsync(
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
                $"SELECT COUNT(*) FROM \"{escapedTable}\"";

            await using var command =
                new SqliteCommand(sql, connection);

            var result =
                await command.ExecuteScalarAsync(cancellationToken);

            return Convert.ToInt64(result);
        }

        public async Task<Dictionary<string, object?>> GetRowByIdAsync(
            string tableName,
            long id,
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
                $"SELECT * FROM \"{escapedTable}\" WHERE Id = @id";

            await using var command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                throw new KeyNotFoundException(
                    $"No row with ID '{id}' was found in table '{tableName}'.");
            }

            var row =
                new Dictionary<string, object?>();

            for (int i = 0; i < reader.FieldCount; i++)
            {
                string columnName = reader.GetName(i);

                object? value = reader.IsDBNull(i)
                    ? null
                    : reader.GetValue(i);

                row[columnName] = value;
            }

            return row;
        }

        public async Task<Dictionary<string, object?>> GetColumnByIdAsync(
            string tableName,
            long id,
            string columnName,
            CancellationToken cancellationToken = default)
        {
            if (!await _tableService.TableExistsAsync(
                tableName, cancellationToken))
            {
                throw new KeyNotFoundException(
                    $"Table '{tableName}' was not found.");
            }

            string escapedTable =
                tableName.Replace("\"", "\"\"");

            string escapedColumn =
                columnName.Replace("\"", "\"\"");

            await using var connection =
                await _databaseConnection.OpenConnectionAsync(cancellationToken);

            string sql =
                $"SELECT \"{escapedColumn}\" FROM \"{escapedTable}\" WHERE Id = @id";

            await using var command =
                new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            await using var reader =
                await command.ExecuteReaderAsync(cancellationToken);

            if (!await reader.ReadAsync(cancellationToken))
            {
                throw new KeyNotFoundException(
                    $"ID '{id}' was not found.");
            }

            return new Dictionary<string, object?>
            {
                {
                    columnName,
                    reader.IsDBNull(0) ? null : reader.GetValue(0)
                }
            };
        }
    }
}