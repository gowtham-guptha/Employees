using Employee.Employee.BL.Interfaces;
using Employee.Employee.BL.Helper;
using Dapper;

namespace Employee.Employee.BL.Services
{
    public class TableCreationService : ITableCreationService
    {
        private readonly DbHelper _dbHelper;

        public TableCreationService(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task CreateTablesAsync()
        {
            using var connection = _dbHelper.CreateConnection();

            var employeeTable = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    Id UUID PRIMARY KEY,
                    Name VARCHAR(100) NOT NULL,
                    Email VARCHAR(100) NOT NULL UNIQUE,
                    Department VARCHAR(100),
                    CreatedDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP );";

            var transactionTable = @"
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id UUID PRIMARY KEY,
                    UserId UUID NOT NULL REFERENCES Employees(Id) ON DELETE CASCADE,
                    Amount DECIMAL(18,2) NOT NULL,
                    Type VARCHAR(10) NOT NULL CHECK (Type IN ('Credit','Debit')),
                    CreatedDate TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP );";

            await connection.ExecuteAsync(employeeTable);
            await connection.ExecuteAsync(transactionTable);
        }
    }
}
