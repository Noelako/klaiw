
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using HelpAPI.Services;

namespace HelpAPI.Controllers
{
    [ApiController]
    [Route("api/database")]
    public class PelatesController : ControllerBase
    {
        private readonly ServiceVasis _databaseService;

        public PelatesController(ServiceVasis databaseService)
        {
            _databaseService = databaseService;
        }

        //  /api/database/tables

        [HttpGet("tables")]
        public IActionResult GetTables()
        {
            try
            {
                return Ok(_databaseService.GetDatabaseContents());
            }
            catch (SqliteException)
            {
                return StatusCode(500, new
                {
                    Error = "SQLite database error"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Error = "Server error"
                });
            }
        }

        //  /api/database/tables/BIG_JOHN

        [HttpGet("tables/{tableName}")]
        public IActionResult GetTable(string tableName)
        {
            try
            {
                return Ok(_databaseService.GetTable(tableName));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    Error = "Table not found",
                    Table = tableName
                });
            }
            catch (SqliteException)
            {
                return StatusCode(500, new
                {
                    Error = "SQLite database error"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Error = "Server error"
                });
            }
        }

        // /api/database/tables/BIG_JOHN/columns

        [HttpGet("tables/{tableName}/columns")]
        public IActionResult GetColumns(string tableName)
        {
            try
            {
                return Ok(_databaseService.GetColumns(tableName));
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    Error = "Table not found",
                    Table = tableName
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Error = "Server error"
                });
            }
        }

        //  /api/database/tables/BIG_JOHN/count

        [HttpGet("tables/{tableName}/count")]
        public IActionResult GetRowCount(string tableName)
        {
            try
            {
                return Ok(new
                {
                    Table = tableName,
                    TotalRows = _databaseService.GetRowCount(tableName)
                });
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new
                {
                    Error = "Table not found",
                    Table = tableName
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Error = "Server error"
                });
            }
        }
        [HttpGet("tables/{tableName}/{id}")]
        public IActionResult GetRowById(
    string tableName,
    long id)
        {
            try
            {
                var result = _databaseService.GetRowById(
                    tableName,
                    id);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        //  /api/database/status

        [HttpGet("status")]
        public IActionResult GetDatabaseStatus()
        {
            try
            {
                return Ok(new
                {
                    Database = "SQLite",
                    Status = _databaseService.IsDatabaseAvailable()
                        ? "Connected"
                        : "Disconnected",
                    ReadOnly = true
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    Database = "SQLite",
                    Status = "Unavailable",
                    ReadOnly = true
                });
            }
        }
    }
}
