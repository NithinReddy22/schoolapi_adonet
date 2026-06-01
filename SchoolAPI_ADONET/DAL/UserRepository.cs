using Microsoft.Data.SqlClient;
using SchoolAPI_ADONET.Helpers;
using SchoolAPI_ADONET.Models;
using SchoolAPI_ADONET.Interfaces;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SchoolAPI_ADONET.DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly DbHelper _dbHelper;

        public UserRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToLower();
        }

        public async Task<bool> EmailExists(string email)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "SELECT COUNT(1) FROM Users WHERE Email = @Email";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            
            var count = (int)await command.ExecuteScalarAsync();
            return count > 0;
        }

        public async Task<bool> CreateUser(User user)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = @"INSERT INTO Users (Name, Dob, Designation, Email, PasswordHash) 
                          VALUES (@Name, @Dob, @Designation, @Email, @PasswordHash)";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Name", user.Name);
            command.Parameters.AddWithValue("@Dob", user.Dob);
            command.Parameters.AddWithValue("@Designation", user.Designation);
            command.Parameters.AddWithValue("@Email", user.Email);
            command.Parameters.AddWithValue("@PasswordHash", HashPassword(user.PasswordHash));
            
            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            
            var query = "SELECT Id, Name, Dob, Designation, Email, PasswordHash FROM Users WHERE Email = @Email";
            using var command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Email", email);
            
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new User
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Dob = reader.GetDateTime(2),
                    Designation = reader.GetString(3),
                    Email = reader.GetString(4),
                    PasswordHash = reader.GetString(5)
                };
            }
            return null;
        }

        public bool VerifyPassword(string plainPassword, string hashedPassword)
        {
            return HashPassword(plainPassword) == hashedPassword;
        }
    }
}