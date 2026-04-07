namespace Employee.Employee.DAL
{
    public class TransactionBalance
    {
        public Guid EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal NetBalance { get; set; }
    }
}
