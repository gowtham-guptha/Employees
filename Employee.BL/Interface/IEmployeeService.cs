using Employee.Employee.DAL;

namespace Employee.Employee.BL.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employees>> GetEmployees(int pageNumber, int pageSize, string? search);
        Task<Employees?> GetEmployee(Guid id);
        Task<int> AddEmployee(Employees employee);
        Task<int> UpdateEmployee(Employees employee);
        Task<int> DeleteEmployee(Guid id);
    }
}
