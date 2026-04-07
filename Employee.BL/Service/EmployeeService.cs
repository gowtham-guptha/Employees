using Dapper;
using Employee.Employee.BL.Helper;
using Employee.Employee.BL.Interfaces;
using Employee.Employee.DAL;

namespace Employee.Employee.BL.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly DbHelper _context;

        public EmployeeService(DbHelper context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Employees>> GetEmployees(int pageNumber, int pageSize, string? search)
        {
            var query = @"SELECT * FROM Employees 
                          WHERE (@search IS NULL OR Name ILIKE '%' || @search || '%' OR Department ILIKE '%' || @search || '%')
                          ORDER BY CreatedDate DESC
                          OFFSET @offset LIMIT @limit";

            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Employees>(query, new { search, offset = (pageNumber - 1) * pageSize, limit = pageSize });
        }

        public async Task<Employees?> GetEmployee(Guid id)
        {
            var query = "SELECT * FROM Employees WHERE Id = @id";
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Employees>(query, new { id });
        }

        public async Task<int> AddEmployee(Employees employee)
        {
            var query = @"INSERT INTO Employees (Id, Name, Email, Department, CreatedDate)
                          VALUES (@Id, @Name, @Email, @Department, @CreatedDate)";
            using var connection = _context.CreateConnection();
            return await connection.ExecuteAsync(query, employee);
        }

        public async Task<int> UpdateEmployee(Employees employee)
        {
            var query = @"UPDATE Employees SET Name=@Name, Email=@Email, Department=@Department WHERE Id=@Id";
            using var connection = _context.CreateConnection();
            return await connection.ExecuteAsync(query, employee);
        }

        public async Task<int> DeleteEmployee(Guid id)
        {
            var query = "DELETE FROM Employees WHERE Id=@id";
            using var connection = _context.CreateConnection();
            return await connection.ExecuteAsync(query, new { id });
        }
    }
}
