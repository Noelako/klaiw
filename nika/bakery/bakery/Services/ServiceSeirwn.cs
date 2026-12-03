using System.Text.Json;
using Microsoft.Data.Sqlite;
using bakery.Data;
using bakery.Models;

namespace bakery.Services
{
    public class ServiceSeirwn
    {
        private readonly VasiConnection _databaseConnection;
        private readonly ServiceTrapeziwn _tableService;
        private readonly GirlService _schemaService;

        public ServiceSeirwn(VasiConnection databaseConnection, ServiceTrapeziwn tableService, GirlService schemaService)
        {
            _databaseConnection = databaseConnection;
            _tableService = tableService;
            _schemaService = schemaService;
        }

        public async Task<Trapezata> GetRowsFromTableAsync(string tableName, CancellationToken cancellationToken = default)
        {
            if (!await _tableService.TableExistsAsync(tableName, cancellationToken))
                throw new KeyNotFoundException($"Table '{tableName}' was not found.");

            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            string sql = $"SELECT * FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)}";
            await using var command = new SqliteCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            var rows = await ReadRowsAsync(reader, cancellationToken);
            return new Trapezata { Table = tableName, TotalRows = rows.Count, Data = rows };
        }

        public async Task<long> GetRowCountAsync(string tableName, CancellationToken cancellationToken = default)
        {
            if (!await _tableService.TableExistsAsync(tableName, cancellationToken))
                throw new KeyNotFoundException($"Table '{tableName}' was not found.");

            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            string sql = $"SELECT COUNT(*) FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)}";
            await using var command = new SqliteCommand(sql, connection);
            return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
        }

        public async Task<Dictionary<string, object?>> GetRowByIdAsync(string tableName, long id, CancellationToken cancellationToken = default)
        {
            string primaryKey = await _schemaService.GetPrimaryKeyAsync(tableName, cancellationToken);
            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            string sql = $"SELECT * FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)} WHERE {ServiceTrapeziwn.QuoteIdentifier(primaryKey)} = @id";
            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                throw new KeyNotFoundException($"No row with ID '{id}' was found in table '{tableName}'.");
            return await ReadCurrentRowAsync(reader, cancellationToken);
        }

        public async Task<Dictionary<string, object?>> CreateRowAsync(string tableName, JsonElement values, CancellationToken cancellationToken = default)
        {
            var columns = await GetWritableColumnsAsync(tableName, cancellationToken);
            var supplied = GetJsonProperties(values);
            ValidateColumns(supplied.Keys, columns);
            if (supplied.Count == 0) throw new ArgumentException("Provide at least one column value.");

            string names = string.Join(", ", supplied.Keys.Select(ServiceTrapeziwn.QuoteIdentifier));
            string parameters = string.Join(", ", supplied.Keys.Select((_, i) => $"@p{i}"));
            string sql = $"INSERT INTO {ServiceTrapeziwn.QuoteIdentifier(tableName)} ({names}) VALUES ({parameters});";

            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            await using (var command = new SqliteCommand(sql, connection))
            {
                AddParameters(command, supplied);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }

            var primaryKeyColumn = columns.First(c => c.IsPrimaryKey);
            string primaryKey = primaryKeyColumn.Name;
            object? id;
            if (supplied.TryGetValue(primaryKey, out var suppliedId))
            {
                id = suppliedId;
            }
            else if (primaryKeyColumn.Type.Contains("INT", StringComparison.OrdinalIgnoreCase))
            {
                id = await GetLastInsertIdAsync(connection, cancellationToken);
            }
            else
            {
                throw new ArgumentException($"Primary key '{primaryKey}' must be supplied when creating a row in this table.");
            }

            if (id is null || id == DBNull.Value) throw new InvalidOperationException("Could not determine the new row ID.");
            return await GetRowByKeyAsync(connection, tableName, primaryKey, id, cancellationToken);
        }

        public async Task<Dictionary<string, object?>> UpdateRowAsync(string tableName, long id, JsonElement values, bool partial, CancellationToken cancellationToken = default)
        {
            var columns = await GetWritableColumnsAsync(tableName, cancellationToken);
            var supplied = GetJsonProperties(values);
            ValidateColumns(supplied.Keys, columns);
            if (supplied.Count == 0) throw new ArgumentException("Provide at least one column value.");

            if (!partial)
            {
                var required = columns.Where(c => !c.IsPrimaryKey).Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
                var missing = required.Where(name => !supplied.Keys.Contains(name, StringComparer.OrdinalIgnoreCase)).ToList();
                if (missing.Count > 0)
                    throw new ArgumentException("PUT requires values for all non-primary-key columns. Missing: " + string.Join(", ", missing));
            }

            string primaryKey = await _schemaService.GetPrimaryKeyAsync(tableName, cancellationToken);
            string assignments = string.Join(", ", supplied.Keys.Select((name, i) => $"{ServiceTrapeziwn.QuoteIdentifier(name)} = @p{i}"));
            string sql = $"UPDATE {ServiceTrapeziwn.QuoteIdentifier(tableName)} SET {assignments} WHERE {ServiceTrapeziwn.QuoteIdentifier(primaryKey)} = @id";

            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            await using (var command = new SqliteCommand(sql, connection))
            {
                AddParameters(command, supplied);
                command.Parameters.AddWithValue("@id", id);
                int affected = await command.ExecuteNonQueryAsync(cancellationToken);
                if (affected == 0)
                {
                    bool exists = await RowExistsAsync(connection, tableName, primaryKey, id, cancellationToken);
                    if (!exists) throw new KeyNotFoundException($"Row '{id}' was not found in table '{tableName}'.");
                }
            }

            return await GetRowByKeyAsync(connection, tableName, primaryKey, id, cancellationToken);
        }

        public async Task<bool> DeleteRowAsync(string tableName, long id, CancellationToken cancellationToken = default)
        {
            string primaryKey = await _schemaService.GetPrimaryKeyAsync(tableName, cancellationToken);
            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            string sql = $"DELETE FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)} WHERE {ServiceTrapeziwn.QuoteIdentifier(primaryKey)} = @id";
            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
        }

        public async Task<Dictionary<string, object?>> GetColumnByIdAsync(string tableName, long id, string columnName, CancellationToken cancellationToken = default)
        {
            var columns = await _schemaService.GetColumnsAsync(tableName, cancellationToken);
            if (!columns.Any(c => string.Equals(c.Name, columnName, StringComparison.OrdinalIgnoreCase)))
                throw new KeyNotFoundException($"Column '{columnName}' was not found in table '{tableName}'.");
            string primaryKey = await _schemaService.GetPrimaryKeyAsync(tableName, cancellationToken);
            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            string sql = $"SELECT {ServiceTrapeziwn.QuoteIdentifier(columnName)} FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)} WHERE {ServiceTrapeziwn.QuoteIdentifier(primaryKey)} = @id";
            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            object? value = await command.ExecuteScalarAsync(cancellationToken);
            if (value is null) throw new KeyNotFoundException($"Row '{id}' was not found.");
            return new Dictionary<string, object?> { [columnName] = value == DBNull.Value ? null : value };
        }

        private async Task<List<Columnfo>> GetWritableColumnsAsync(string tableName, CancellationToken cancellationToken)
        {
            var columns = await _schemaService.GetColumnsAsync(tableName, cancellationToken);
            if (columns.Count == 0) throw new InvalidOperationException($"Table '{tableName}' has no columns.");
            return columns;
        }

        private static Dictionary<string, object?> GetJsonProperties(JsonElement values)
        {
            if (values.ValueKind != JsonValueKind.Object)
                throw new ArgumentException("The request body must be a JSON object.");
            var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in values.EnumerateObject())
            {
                if (!result.TryAdd(property.Name, ConvertJsonValue(property.Value)))
                    throw new ArgumentException($"Duplicate property '{property.Name}'.");
            }
            return result;
        }

        private static object? ConvertJsonValue(JsonElement value) => value.ValueKind switch
        {
            JsonValueKind.Null => DBNull.Value,
            JsonValueKind.True => 1L,
            JsonValueKind.False => 0L,
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number when value.TryGetInt64(out long integer) => integer,
            JsonValueKind.Number => value.GetDouble(),
            JsonValueKind.Array or JsonValueKind.Object => value.GetRawText(),
            _ => DBNull.Value
        };

        private static void ValidateColumns(IEnumerable<string> names, List<Columnfo> columns)
        {
            foreach (string name in names)
            {
                var column = columns.FirstOrDefault(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));
                if (column is null) throw new ArgumentException($"Column '{name}' does not exist in this table.");
                if (column.IsPrimaryKey) throw new ArgumentException($"Primary key column '{name}' cannot be changed through this endpoint.");
            }
        }

        private static void AddParameters(SqliteCommand command, Dictionary<string, object?> values)
        {
            int index = 0;
            foreach (var pair in values)
                command.Parameters.AddWithValue($"@p{index++}", pair.Value ?? DBNull.Value);
        }

        private static async Task<object?> GetLastInsertIdAsync(SqliteConnection connection, CancellationToken cancellationToken)
        {
            await using var command = new SqliteCommand("SELECT last_insert_rowid()", connection);
            return await command.ExecuteScalarAsync(cancellationToken);
        }

        private static async Task<bool> RowExistsAsync(SqliteConnection connection, string tableName, string primaryKey, object id, CancellationToken cancellationToken)
        {
            string sql = $"SELECT EXISTS(SELECT 1 FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)} WHERE {ServiceTrapeziwn.QuoteIdentifier(primaryKey)} = @id)";
            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken)) > 0;
        }

        private static async Task<Dictionary<string, object?>> GetRowByKeyAsync(SqliteConnection connection, string tableName, string primaryKey, object id, CancellationToken cancellationToken)
        {
            string sql = $"SELECT * FROM {ServiceTrapeziwn.QuoteIdentifier(tableName)} WHERE {ServiceTrapeziwn.QuoteIdentifier(primaryKey)} = @id";
            await using var command = new SqliteCommand(sql, connection);
            command.Parameters.AddWithValue("@id", id);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken)) throw new KeyNotFoundException("The requested row was not found.");
            return await ReadCurrentRowAsync(reader, cancellationToken);
        }

        private static async Task<List<Dictionary<string, object?>>> ReadRowsAsync(SqliteDataReader reader, CancellationToken cancellationToken)
        {
            var rows = new List<Dictionary<string, object?>>();
            while (await reader.ReadAsync(cancellationToken)) rows.Add(await ReadCurrentRowAsync(reader, cancellationToken));
            return rows;
        }

        private static Task<Dictionary<string, object?>> ReadCurrentRowAsync(SqliteDataReader reader, CancellationToken cancellationToken)
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            return Task.FromResult(row);
        }
    }
}
