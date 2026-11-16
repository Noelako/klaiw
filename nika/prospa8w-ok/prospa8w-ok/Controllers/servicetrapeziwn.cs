
using Microsoft.Data.Sqlite;
using HelpAPI.Data;
using HelpAPI.Models;

namespace HelpAPI.Services
{
    public class ServiceTrapeziwn
    {
        private readonly VasiConnection _databaseConnection;

        public ServiceTrapeziwn(VasiConnection databaseConnection)
        {
            _databaseConnection = databaseConnection;
        }

        

        public List<TrapezInfo> GetAllTables()
        {
            using var connection =
                _databaseConnection.OpenConnection();

            const string sql = @"
                SELECT name
                FROM sqlite_master
                WHERE type = 'table'
                AND name NOT LIKE 'sqlite_%'
                ORDER BY name";

            using var command = new SqliteCommand(sql, connection);
            using var reader = command.ExecuteReader();

            var tables = new List<TrapezInfo>();

            while (reader.Read())
            {
                tables.Add(new TrapezInfo
                {
                    Name = reader.GetString(0)
                });
            }

            return tables;
        }

        

        public bool TableExists(string tableName)
        {
            using var connection =
                _databaseConnection.OpenConnection();

            const string sql = @"
                SELECT COUNT(*)
                FROM sqlite_master
                WHERE type = 'table'
                AND name = @name";

            using var command = new SqliteCommand(sql, connection);

            command.Parameters.AddWithValue("@name", tableName);

            return Convert.ToInt64(command.ExecuteScalar()) > 0;
        }
    }
}
