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

        //  api/database/tables



        [HttpGet("tables")]
        public async Task<IActionResult> GetTables(
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(await _databaseService.GetAllTablesAsync(cancellationToken));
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



        // api/database/tables/BIG_JOHN

        [HttpGet("tables/{tableName}")]
        [HttpGet("{tableName}")]
        public async Task<IActionResult> GetTable(
            string tableName,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(
                    await _databaseService.GetTableAsync(
                        tableName, cancellationToken));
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

        //  api/database/tables/BIG_JOHN/columns

        [HttpGet("tables/{tableName}/columns")]
        [HttpGet("{tableName}/columns")]
        public async Task<IActionResult> GetColumns(
            string tableName,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(
                    await _databaseService.GetColumnsAsync(
                        tableName, cancellationToken));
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

        //  api/database/tables/BIG_JOHN/count

        [HttpGet("tables/{tableName}/count")]
        [HttpGet("{tableName}/count")]
        public async Task<IActionResult> GetRowCount(
            string tableName,
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(new
                {
                    Table = tableName,
                    TotalRows =
                        await _databaseService.GetRowCountAsync(
                            tableName, cancellationToken)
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

        //  api/database/tables/BIG_JOHN/45

        [HttpGet("tables/{tableName}/{id:long}")]
        [HttpGet("{tableName}/{id:long}")]
        public async Task<IActionResult> GetRowById(
            string tableName,
            long id,
            CancellationToken cancellationToken)
        {
            try
            {
                var result =
                    await _databaseService.GetRowByIdAsync(
                        tableName, id, cancellationToken);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (SqliteException)
            {
                return StatusCode(500, new
                {
                    Error = "SQLite database error"
                });
            }
        }

        //  api/database/status

        [HttpGet("status")]
        public async Task<IActionResult> GetDatabaseStatus(
            CancellationToken cancellationToken)
        {
            try
            {
                return Ok(new
                {
                    Database = "SQLite",

                    Status =
                        await _databaseService.IsDatabaseAvailableAsync(
                            cancellationToken)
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