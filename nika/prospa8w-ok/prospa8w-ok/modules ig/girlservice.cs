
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


        public List<Columnfo> GetColumns(string tableName)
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

            string sql = $"PRAGMA table_info(\"{escapedTable}\")";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            var columns = new List<Columnfo>();

            while (reader.Read())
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
