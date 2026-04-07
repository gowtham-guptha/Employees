using Employee.Employee.DAL;

namespace Employee.Employee.BL.Interfaces
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionBalance>> GetNetBalances();
        Task InsertTransactionAsync(Guid userId, decimal amount, string type);
    }
}
