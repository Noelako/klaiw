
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

        public List<TrapezInfo> GetAllTables()
        {
            return _tableService.GetAllTables();
        }

        // ACTION 2: GET ONE TABLE

        public Trapezata GetTable(string tableName)
        {
            return _rowService.GetRowsFromTable(tableName);
        }

        // ACTION 3: GET ALL TABLES AND THEIR ROWS

        public Dictionary<string, List<Dictionary<string, object?>>>
            GetDatabaseContents()
        {
            var result =
                new Dictionary<string, List<Dictionary<string, object?>>>();

            var tables = _tableService.GetAllTables();

            foreach (var table in tables)
            {
                var tableData =
                    _rowService.GetRowsFromTable(table.Name);

                result[table.Name] = tableData.Data;
            }

            return result;
        }

        // ACTION 4: GET TABLE COLUMNS

        public List<Columnfo> GetColumns(string tableName)
        {
            return _schemaService.GetColumns(tableName);
        }

        // ACTION 5: GET ROW COUNT

        public long GetRowCount(string tableName)
        {
            return _rowService.GetRowCount(tableName);
        }

        // ACTION 6: CHECK DATABASE CONNECTION

        public bool IsDatabaseAvailable()
        {
            using var connection =
                _databaseConnection.OpenConnection();

            return connection.State ==
                System.Data.ConnectionState.Open;
        }
        // ACTION 7: GET ROW BY ID

        public Dictionary<string, object?> GetRowById(
            string tableName,
            int id)
        {
            return _rowService.GetRowById(tableName, id);
        }
        public Dictionary<string, object?> GetColumnById(
        string tableName,
        int id,
        string columnName)
        {
            return _rowService.GetColumnById(
                tableName,
                id,
                columnName);
        }
    }
}
