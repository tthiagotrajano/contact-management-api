using ContactManagement.Interfaces;
using ContactManagement.Model;
using Dapper;
using Npgsql;

namespace ContactManagement.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

        public User? GetByEmail(string email)
        {
            using var conn = GetConnection();
            var sql = @"SELECT 
                id,
                name,
                email,
                password_hash AS PasswordHash,
                create_date AS CreateDate
            FROM users
            WHERE email = @Email";
            return conn.QueryFirstOrDefault<User>(sql, new { Email = email });
        }

        public void Insert(User user)
        {
            using var conn = GetConnection();
            var sql = @"INSERT INTO users (name, email, password_hash, create_date)
                        VALUES (@Name, @Email, @PasswordHash, @CreateDate)";
            conn.Execute(sql, user);
        }
    }
}
