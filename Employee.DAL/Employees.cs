namespace Employee.Employee.DAL
{
    public class Employees
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Department { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
