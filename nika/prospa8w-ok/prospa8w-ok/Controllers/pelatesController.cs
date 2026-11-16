//using Microsoft.AspNetCore.Mvc;

//namespace prospa8w_ok.Controllers
//{
//    [ApiController]
//    [Route("[controller]")]
//    public class PelatesController : ControllerBase
//    {
//        private static readonly string[] Summaries =
//        [
//            "ID", "Name", "Email"
//        ];

//        [HttpGet("Pelates")]
//        public IEnumerable<Pelates> Get()
//        {
//            return Enumerable.Range(1, 5).Select(index => new Pelates
//            {
//               ID = 
//               Name = Random.Shared.Next(-20, 55),
//                  Email = Summaries[Random.Shared.Next(Summaries.Length)]
//              })
//            .ToArray();
//        }
//    }
//}





using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.Collections.Generic;

namespace HelpAPI.Controllers
{
    [ApiController]
    [Route("api/database")]
    public class DatabaseController : ControllerBase
    {
        private readonly string _connectionString =
            @"Data Source=C:\Users\Praktiki3\Git\help.db";

        // ==========================================
        // GET ALL TABLES AND ALL THEIR ROWS
        // GET: /api/database/tables
        // ==========================================

        [HttpGet("tables")]
        public IActionResult GetTables()
        {
            try
            {
                using var connection =
                    new SqliteConnection(_connectionString);

                connection.Open();

                // Get all table names

                string tablesSql = @"
                    SELECT name
                    FROM sqlite_master
                    WHERE type = 'table'
                    AND name NOT LIKE 'sqlite_%'
                    ORDER BY name";

                List<string> tables = new List<string>();

                using (var command = new SqliteCommand(tablesSql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tables.Add(reader.GetString(0));
                    }
                }

                // Store all table data

                var result = new Dictionary<string, object>();

                foreach (string table in tables)
                {
                    string escapedTable = table.Replace("\"", "\"\"");

                    string sql = $"SELECT * FROM \"{escapedTable}\"";

                    using var command =
                        new SqliteCommand(sql, connection);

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

                    result[table] = rows;
                }

                return Ok(result);
            }
            catch (SqliteException ex)
            {
                return StatusCode(500, new
                {
                    Error = "SQLite database error",
                    Details = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Error = "Server error",
                    Details = ex.Message
                });
            }
        }

        // ==========================================
        // GET ROWS FROM ONE SPECIFIC TABLE
        // GET: /api/database/tables/BIG_JOHN
        // ==========================================

        [HttpGet("tables/{tableName}")]
        public IActionResult GetTable(string tableName)
        {
            try
            {
                using var connection =
                    new SqliteConnection(_connectionString);

                connection.Open();

                string checkSql = @"
                    SELECT COUNT(*)
                    FROM sqlite_master
                    WHERE type = 'table'
                    AND name = @name";

                using var checkCommand =
                    new SqliteCommand(checkSql, connection);

                checkCommand.Parameters.AddWithValue("@name", tableName);

                long exists = (long)checkCommand.ExecuteScalar()!;

                if (exists == 0)
                {
                    return NotFound(new
                    {
                        Error = "Table not found",
                        Table = tableName
                    });
                }

                string escapedTable = tableName.Replace("\"", "\"\"");

                string sql = $"SELECT * FROM \"{escapedTable}\"";

                using var command =
                    new SqliteCommand(sql, connection);

                using var reader = command.ExecuteReader();

                var rows = new List<Dictionary<string, object?>>();

                while (reader.Read())
                {
                    var row = new Dictionary<string, object?>();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        row[reader.GetName(i)] =
                            reader.IsDBNull(i) ? null : reader.GetValue(i);
                    }

                    rows.Add(row);
                }

                return Ok(new
                {
                    Table = tableName,
                    TotalRows = rows.Count,
                    Data = rows
                });
            }
            catch (SqliteException ex)
            {
                return StatusCode(500, new
                {
                    Error = "SQLite database error",
                    Details = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Error = "Server error",
                    Details = ex.Message
                });
            }
        }
    }
}
