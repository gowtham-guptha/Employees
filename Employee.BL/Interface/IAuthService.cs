using Employee.Employee.DAL;

namespace Employee.Employee.BL.Interfaces
{
    public interface IAuthService
    {
        string? Authenticate(UserLogin login);
    }
}
