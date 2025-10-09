using FeedBackend.Modell;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FeedBackend.AuthServices
{
    public interface ILoginService
    {
        Task<User> LoginAsync(string username, string password);
    }
    public class LoginService(FeedDbContext context) : ILoginService
    {
        private readonly FeedDbContext _context = context;
        public async Task<User> LoginAsync(string username, string password)
        {
            Console.WriteLine($"[DEBUG] Input -> username={username}, password={password}");
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            Console.WriteLine($"[DEBUG] Found user -> Id={user.Id}, Username={user.Username}");
            if (user == null)
               throw new ValidationException("Invalid username or Password");

            bool verified = BCrypt.Net.BCrypt.EnhancedVerify(password, user.PasswordHash);

            if (!verified)
                throw new ValidationException("Invalid username or Password");

            return user;


        }

    }
}
