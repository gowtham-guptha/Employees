namespace Employee.Employee.BL.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string email, string role);
    }
}
