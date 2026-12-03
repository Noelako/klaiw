using bakery.Data;
using bakery.Models;

namespace bakery.Services
{
    public class ServiceVasis
    {
        private readonly ServiceTrapeziwn _tableService;
        private readonly ServiceSeirwn _rowService;
        private readonly GirlService _schemaService;
        private readonly VasiConnection _databaseConnection;

        public ServiceVasis(ServiceTrapeziwn tableService, ServiceSeirwn rowService, GirlService schemaService, VasiConnection databaseConnection)
        {
            _tableService = tableService;
            _rowService = rowService;
            _schemaService = schemaService;
            _databaseConnection = databaseConnection;
        }

        public Task<List<TrapezInfo>> GetAllTablesAsync(CancellationToken cancellationToken = default) =>
            _tableService.GetAllTablesAsync(cancellationToken);

        public Task<Trapezata> GetTableAsync(string tableName, CancellationToken cancellationToken = default) =>
            _rowService.GetRowsFromTableAsync(tableName, cancellationToken);

        public async Task<Dictionary<string, List<Dictionary<string, object?>>>> GetDatabaseContentsAsync(CancellationToken cancellationToken = default)
        {
            var result = new Dictionary<string, List<Dictionary<string, object?>>>();
            var tables = await _tableService.GetAllTablesAsync(cancellationToken);
            foreach (var table in tables)
            {
                var data = await _rowService.GetRowsFromTableAsync(table.Name, cancellationToken);
                result[table.Name] = data.Data;
            }
            return result;
        }

        public Task<List<Columnfo>> GetColumnsAsync(string tableName, CancellationToken cancellationToken = default) =>
            _schemaService.GetColumnsAsync(tableName, cancellationToken);

        public Task<long> GetRowCountAsync(string tableName, CancellationToken cancellationToken = default) =>
            _rowService.GetRowCountAsync(tableName, cancellationToken);

        public async Task<bool> IsDatabaseAvailableAsync(CancellationToken cancellationToken = default)
        {
            await using var connection = await _databaseConnection.OpenConnectionAsync(cancellationToken);
            return connection.State == System.Data.ConnectionState.Open;
        }

        public Task<Dictionary<string, object?>> GetRowByIdAsync(string tableName, long id, CancellationToken cancellationToken = default) =>
            _rowService.GetRowByIdAsync(tableName, id, cancellationToken);

        public Task<Dictionary<string, object?>> GetColumnByIdAsync(string tableName, long id, string columnName, CancellationToken cancellationToken = default) =>
            _rowService.GetColumnByIdAsync(tableName, id, columnName, cancellationToken);
    }
}
