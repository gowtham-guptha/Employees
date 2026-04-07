using Employee.Employee.BL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _tran;

        public TransactionsController(ITransactionService tran)
        {
            _tran = tran;
        }

        [HttpGet("netBalance")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetNetBalance()
        {
            var balances = await _tran.GetNetBalances();
            return Ok(balances);
        }

         [HttpPost("insertTransaction")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> InsertTransaction(Guid userId, decimal amount, string type)
        {
            await _tran.InsertTransactionAsync(userId, amount, type);
            return Ok("Transaction inserted successfully.");
        }
    }
}
