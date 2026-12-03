using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace HelpAPI.Data
{
    public class VasiConnection
    {
        private readonly string _connectionString;

        public VasiConnection(IConfiguration configuration)
        {
            _connectionString =
                configuration["Database:ConnectionString"]
                ?? throw new InvalidOperationException(
                    "Database connection string is missing.");
        }

        public async Task<SqliteConnection> OpenConnectionAsync(
            CancellationToken cancellationToken = default)
        {
            var connection = new SqliteConnection(_connectionString);

            try
            {
                await connection.OpenAsync(cancellationToken);
                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}