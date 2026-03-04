using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite; // Switched to SQLite
using OfficeOpenXml;

[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase
{
    // Points to the SQLite file seeded at startup
    private readonly string _connectionString = "Data Source=reports.db";

    [HttpGet("{reportId}")]
    public async Task<IActionResult> GetReportData(string reportId)
    {
        try 
        {
            string query = await GetQueryFromDb(reportId);
            using var connection = new SqliteConnection(_connectionString);
            
            // Dapper handles the mapping to JSON-friendly dynamic objects
            var data = await connection.QueryAsync<dynamic>(query);
            return Ok(data);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{reportId}/export/excel")]
    public async Task<IActionResult> ExportExcel(string reportId)
    {
        // 1. Get the data as a list of dictionaries for EPPlus
        var data = await GetReportDataList(reportId);
        if (data == null || !data.Any()) return NotFound("No data found to export.");

        ExcelPackage.License.SetNonCommercialPersonal("AccDev"); // Set license context for EPPlus
        
        using var package = new ExcelPackage();
        var worksheet = package.Workbook.Worksheets.Add("Report Output");

        // 2. Load data dynamically into the sheet
        worksheet.Cells["A1"].LoadFromDictionaries(data, true); 
        worksheet.Cells.AutoFitColumns();

        var stream = new MemoryStream(package.GetAsByteArray());
        return File(stream, 
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", 
            $"{reportId}_Report.xlsx");
    }

    // Helper: Fetches the raw SQL string from your SQLite metadata table
    private async Task<string> GetQueryFromDb(string id)
    {
        using var connection = new SqliteConnection(_connectionString);
        var sql = "SELECT SqlQuery FROM ReportDefinitions WHERE Id = @reportId";
        var query = await connection.QueryFirstOrDefaultAsync<string>(sql, new { reportId = id });

        return query ?? throw new Exception($"Report definition '{id}' not found in database.");
    }

    // Helper: Formats Dapper results for Excel processing
    private async Task<IEnumerable<IDictionary<string, object>>> GetReportDataList(string reportId)
    {
        string query = await GetQueryFromDb(reportId);
        using var connection = new SqliteConnection(_connectionString);
        var data = await connection.QueryAsync<dynamic>(query);
        
        return data.Select(row => (IDictionary<string, object>)row);
    }

    [HttpGet("menu")]
    public async Task<IActionResult> GetReportList()
    {
        try 
        {
            using var connection = new SqliteConnection(_connectionString);
            // We select the Id (for the URL) and the DisplayName (for the sidebar text)
            var sql = "SELECT Id, Name AS Label FROM ReportDefinitions";
            var reports = await connection.QueryAsync<dynamic>(sql);
            return Ok(reports);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}