using HelpAPI.Data;
using HelpAPI.Models;

namespace HelpAPI.Services
{
    public class ServiceVasis
    {
        private readonly ServiceTrapeziwn _tableService;
        private readonly ServiceSeirwn _rowService;
        private readonly GirlService _schemaService;
        private readonly VasiConnection _databaseConnection;

        public ServiceVasis(
            ServiceTrapeziwn tableService,
            ServiceSeirwn rowService,
            GirlService schemaService,
            VasiConnection databaseConnection)
        {
            _tableService = tableService;
            _rowService = rowService;
            _schemaService = schemaService;
            _databaseConnection = databaseConnection;
        }

        // ACTION 1: GET ALL TABLES

        public Task<List<TrapezInfo>> GetAllTablesAsync(
            CancellationToken cancellationToken = default)
        {
            return _tableService.GetAllTablesAsync(cancellationToken);
        }

        // ACTION 2: GET ONE TABLE

        public Task<Trapezata> GetTableAsync(
            string tableName,
            CancellationToken cancellationToken = default)
        {
            return _rowService.GetRowsFromTableAsync(
                tableName, cancellationToken);
        }

        // ACTION 3: GET ALL TABLES AND THEIR ROWS

        public async Task<Dictionary<string, List<Dictionary<string, object?>>>>
            GetDatabaseContentsAsync(
                CancellationToken cancellationToken = default)
        {
            var result =
                new Dictionary<string, List<Dictionary<string, object?>>>();

            var tables =
                await _tableService.GetAllTablesAsync(cancellationToken);

            foreach (var table in tables)
            {
                var tableData =
                    await _rowService.GetRowsFromTableAsync(
                        table.Name, cancellationToken);

                result[table.Name] = tableData.Data;
            }

            return result;
        }

        // ACTION 4: GET TABLE COLUMNS

        public Task<List<Columnfo>> GetColumnsAsync(
            string tableName,
            CancellationToken cancellationToken = default)
        {
            return _schemaService.GetColumnsAsync(
                tableName, cancellationToken);
        }

        // ACTION 5: GET ROW COUNT

        public Task<long> GetRowCountAsync(
            string tableName,
            CancellationToken cancellationToken = default)
        {
            return _rowService.GetRowCountAsync(
                tableName, cancellationToken);
        }

        // ACTION 6: CHECK DATABASE CONNECTION

        public async Task<bool> IsDatabaseAvailableAsync(
            CancellationToken cancellationToken = default)
        {
            await using var connection =
                await _databaseConnection.OpenConnectionAsync(cancellationToken);

            return connection.State ==
                System.Data.ConnectionState.Open;
        }

        // ACTION 7: GET ROW BY ID

        public Task<Dictionary<string, object?>> GetRowByIdAsync(
            string tableName,
            long id,
            CancellationToken cancellationToken = default)
        {
            return _rowService.GetRowByIdAsync(
                tableName, id, cancellationToken);
        }

        // ACTION 8: GET COLUMN BY ID

        public Task<Dictionary<string, object?>> GetColumnByIdAsync(
            string tableName,
            long id,
            string columnName,
            CancellationToken cancellationToken = default)
        {
            return _rowService.GetColumnByIdAsync(
                tableName, id, columnName, cancellationToken);
        }
    }
}