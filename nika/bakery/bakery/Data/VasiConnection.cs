using Microsoft.Data.Sqlite;

namespace bakery.Data
{
    public class VasiConnection
    {
        private readonly string _connectionString;

        public VasiConnection(IConfiguration configuration, IWebHostEnvironment environment)
        {
            string fileName = configuration["Database:FileName"]
                ?? throw new InvalidOperationException("Database file name is missing.");

            string databasePath = Path.GetFullPath(
                Path.Combine(environment.ContentRootPath, fileName));

            string? directory = Path.GetDirectoryName(databasePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databasePath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                ForeignKeys = true
            }.ToString();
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
