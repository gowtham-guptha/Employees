using Dapper;
using Employee.Employee.BL.Helper;
using Employee.Employee.BL.Interfaces;
using Employee.Employee.DAL;

namespace Employee.Employee.BL.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly DbHelper _context;

        public TransactionService(DbHelper context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TransactionBalance>> GetNetBalances()
        {
            var query = @"
                SELECT e.Id AS EmployeeId, e.Name, COALESCE(SUM(CASE WHEN t.Type = 'Credit' THEN t.Amount 
                    WHEN t.Type = 'Debit' THEN -t.Amount ELSE 0 END), 0) AS NetBalance
                    FROM Employees e
                    LEFT JOIN Transactions t ON e.Id = t.UserId
                    GROUP BY e.Id, e.Name
                    ORDER BY NetBalance DESC;";

            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<TransactionBalance>(query);
        }

         public async Task InsertTransactionAsync(Guid userId, decimal amount, string type)
        {
            using var connection = _context.CreateConnection();

            var sql = @"
                INSERT INTO Transactions (Id, UserId, Amount, Type, CreatedDate)
                VALUES (@Id, @UserId, @Amount, @Type, CURRENT_TIMESTAMP);";

            await connection.ExecuteAsync(sql, new
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Amount = amount,
                Type = type
            });
        }
    }
}
