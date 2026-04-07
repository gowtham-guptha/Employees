using Employee.Employee.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Employee.BL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TableCreationController : ControllerBase
    {
        private readonly ITableCreationService _tableService;

        public TableCreationController(ITableCreationService tableService)
        {
            _tableService = tableService;
        }

        [HttpPost("createTables")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateTables()
        {
            await _tableService.CreateTablesAsync();
            return Ok("Tables created successfully.");
        }
    }
}
