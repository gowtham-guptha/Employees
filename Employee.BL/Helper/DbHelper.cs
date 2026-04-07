using Npgsql;

namespace Employee.Employee.BL.Helper
{
    public class DbHelper
    {
        private readonly IConfiguration _config;
        public DbHelper(IConfiguration config)
        {
            _config = config;
        }

        public NpgsqlConnection CreateConnection()
        {
            return new NpgsqlConnection(_config.GetConnectionString("DefaultConnection"));
        }
    }
}
