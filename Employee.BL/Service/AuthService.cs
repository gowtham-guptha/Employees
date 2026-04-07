using Employee.Employee.BL.Interfaces;
using Employee.Employee.DAL;

namespace Employee.Employee.BL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IJwtService _jwtService;
        private readonly Dictionary<string, (string Password, string Role)> _users = new()
        {
            { "admin@example.com", ("admin123", "Admin") },
            { "user@example.com", ("user123", "User") }
        };

        public AuthService(IJwtService jwtService)
        {
            _jwtService = jwtService;
        }

        public string? Authenticate(UserLogin login)
        {
            if (_users.TryGetValue(login.Email, out var user) && user.Password == login.Password)
            {
                return _jwtService.GenerateToken(login.Email, user.Role);
            }
            return null;
        }
    }
}
