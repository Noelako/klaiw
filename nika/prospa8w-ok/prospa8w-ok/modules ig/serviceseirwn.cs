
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

       

        public Trapezata GetRowsFromTable(string tableName)
        {
            if (!_tableService.TableExists(tableName))
            {
                throw new KeyNotFoundException(
                    $"Table '{tableName}' was not found.");
            }

            using var connection =
                _databaseConnection.OpenConnection();

            string escapedTable =
                tableName.Replace("\"", "\"\"");

            string sql = $"SELECT * FROM \"{escapedTable}\"";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            var rows = new List<Dictionary<string, object?>>();

            while (reader.Read())
            {
                var row = new Dictionary<string, object?>();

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

        

        public long GetRowCount(string tableName)
        {
            if (!_tableService.TableExists(tableName))
            {
                throw new KeyNotFoundException(
                    $"Table '{tableName}' was not found.");
            }

            using var connection =
                _databaseConnection.OpenConnection();

            string escapedTable =
                tableName.Replace("\"", "\"\"");

            string sql = $"SELECT COUNT(*) FROM \"{escapedTable}\"";

            using var command = new SqliteCommand(sql, connection);

            return Convert.ToInt64(command.ExecuteScalar());
        }


        public Dictionary<string, object?> GetRowById(
        string tableName,
        long id)
        {
            if (!_tableService.TableExists(tableName))
            {
                throw new KeyNotFoundException(
                    $"Table '{tableName}' was not found.");
            }

            using var connection =
                _databaseConnection.OpenConnection();

            string escapedTable =
                tableName.Replace("\"", "\"\"");

            string sql = $"SELECT * FROM \"{escapedTable}\" WHERE Id = @id";

            using var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                throw new KeyNotFoundException(
                    $"No row with ID '{id}' was found in table '{tableName}'.");
            }

            var row = new Dictionary<string, object?>();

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
        public Dictionary<string, object?> GetColumnById(
        string tableName,
        long id,
        string columnName)
        {
            if (!_tableService.TableExists(tableName))
            {
                throw new KeyNotFoundException(
                    $"Table '{tableName}' was not found.");
            }

            using var connection =
                _databaseConnection.OpenConnection();

            string sql = $"SELECT \"{columnName}\" FROM \"{tableName}\" WHERE Id = @id";

            using var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();

            if (!reader.Read())
            {
                throw new KeyNotFoundException(
                    $"ID '{id}' was not found.");
            }

            return new Dictionary<string, object?>
    {
        { columnName, reader.IsDBNull(0) ? null : reader.GetValue(0) }
    };
        }
    }

}
