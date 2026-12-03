using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using bakery.Services;

namespace bakery.Controllers
{
    [ApiController]
    [Route("api/database")]
    public class PelatesController : ControllerBase
    {
        private readonly ServiceVasis _databaseService;
        private readonly ServiceSeirwn _rowService;

        public PelatesController(ServiceVasis databaseService, ServiceSeirwn rowService)
        {
            _databaseService = databaseService;
            _rowService = rowService;
        }

        [HttpGet("tables")]
        public async Task<IActionResult> GetTables(CancellationToken cancellationToken)
        {
            try { return Ok(await _databaseService.GetAllTablesAsync(cancellationToken)); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("contents")]
        public async Task<IActionResult> GetDatabaseContents(CancellationToken cancellationToken)
        {
            try { return Ok(await _databaseService.GetDatabaseContentsAsync(cancellationToken)); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("tables/{tableName}")]
        public async Task<IActionResult> GetTable(string tableName, CancellationToken cancellationToken)
        {
            try { return Ok(await _databaseService.GetTableAsync(tableName, cancellationToken)); }
            catch (KeyNotFoundException) { return NotFound(new { Error = "Table not found", Table = tableName }); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("tables/{tableName}/columns")]
        public async Task<IActionResult> GetColumns(string tableName, CancellationToken cancellationToken)
        {
            try { return Ok(await _databaseService.GetColumnsAsync(tableName, cancellationToken)); }
            catch (KeyNotFoundException) { return NotFound(new { Error = "Table not found", Table = tableName }); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("tables/{tableName}/count")]
        public async Task<IActionResult> GetRowCount(string tableName, CancellationToken cancellationToken)
        {
            try { return Ok(new { Table = tableName, TotalRows = await _databaseService.GetRowCountAsync(tableName, cancellationToken) }); }
            catch (KeyNotFoundException) { return NotFound(new { Error = "Table not found", Table = tableName }); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("tables/{tableName}/{id:long}")]
        public async Task<IActionResult> GetRowById(string tableName, long id, CancellationToken cancellationToken)
        {
            try { return Ok(await _databaseService.GetRowByIdAsync(tableName, id, cancellationToken)); }
            catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("tables/{tableName}/{id:long}/columns/{columnName}")]
        public async Task<IActionResult> GetColumnById(string tableName, long id, string columnName, CancellationToken cancellationToken)
        {
            try { return Ok(await _databaseService.GetColumnByIdAsync(tableName, id, columnName, cancellationToken)); }
            catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
            catch (SqliteException) { return StatusCode(500, new { Error = "SQLite database error" }); }
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetDatabaseStatus(CancellationToken cancellationToken)
        {
            try { return Ok(new { Database = "SQLite", Status = await _databaseService.IsDatabaseAvailableAsync(cancellationToken) ? "Connected" : "Disconnected", ReadOnly = false }); }
            catch { return StatusCode(500, new { Database = "SQLite", Status = "Unavailable", ReadOnly = false }); }
        }

        // POST api/database/tables/{tableName} - create a row
        [HttpPost("tables/{tableName}")]
        public async Task<IActionResult> CreateRow(string tableName, [FromBody] JsonElement values, CancellationToken cancellationToken)
        {
            try
            {
                var created = await _rowService.CreateRowAsync(tableName, values, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, created);
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { Error = ex.Message }); }
            catch (SqliteException ex) { return Conflict(new { Error = "SQLite could not insert the row.", Details = ex.Message }); }
        }

        // PUT api/database/tables/{tableName}/{id} - replace all non-key values
        [HttpPut("tables/{tableName}/{id:long}")]
        public async Task<IActionResult> ReplaceRow(string tableName, long id, [FromBody] JsonElement values, CancellationToken cancellationToken)
        {
            try { return Ok(await _rowService.UpdateRowAsync(tableName, id, values, false, cancellationToken)); }
            catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { Error = ex.Message }); }
            catch (SqliteException ex) { return Conflict(new { Error = "SQLite could not update the row.", Details = ex.Message }); }
        }

        // PATCH api/database/tables/{tableName}/{id} - update only supplied values
        [HttpPatch("tables/{tableName}/{id:long}")]
        public async Task<IActionResult> PatchRow(string tableName, long id, [FromBody] JsonElement values, CancellationToken cancellationToken)
        {
            try { return Ok(await _rowService.UpdateRowAsync(tableName, id, values, true, cancellationToken)); }
            catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
            catch (ArgumentException ex) { return BadRequest(new { Error = ex.Message }); }
            catch (SqliteException ex) { return Conflict(new { Error = "SQLite could not update the row.", Details = ex.Message }); }
        }

        // DELETE api/database/tables/{tableName}/{id}
        [HttpDelete("tables/{tableName}/{id:long}")]
        public async Task<IActionResult> DeleteRow(string tableName, long id, CancellationToken cancellationToken)
        {
            try
            {
                bool deleted = await _rowService.DeleteRowAsync(tableName, id, cancellationToken);
                return deleted ? NoContent() : NotFound(new { Error = $"Row '{id}' was not found in table '{tableName}'." });
            }
            catch (KeyNotFoundException ex) { return NotFound(new { Error = ex.Message }); }
            catch (SqliteException ex) { return Conflict(new { Error = "SQLite could not delete the row.", Details = ex.Message }); }
        }
    }
}
