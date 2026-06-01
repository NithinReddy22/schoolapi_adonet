using SchoolAPI_ADONET.Models;
using System.Threading.Tasks;

namespace SchoolAPI_ADONET.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> EmailExists(string email);
        Task<bool> CreateUser(User user);
        Task<User?> GetUserByEmail(string email);
        bool VerifyPassword(string plainPassword, string hashedPassword);
    }
}