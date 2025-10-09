using FeedBackend.Modell;
using FeedBackend.Validators.Registration;
using System.ComponentModel.DataAnnotations;

namespace FeedBackend.AuthServices
{
    public interface IRegisterService
    {
        Task RegisterAsync(string email, string username, string password, string confirmPassword);
    }
    public class RegisterService(IPasswordValidator passwordValidator, IEmailValidator emailValidator, FeedDbContext context) : IRegisterService
    {

        private readonly IPasswordValidator _passwordValidator = passwordValidator;
        private readonly IEmailValidator _emailValidator = emailValidator;
        private readonly FeedDbContext _context = context;
        public async Task RegisterAsync(string email, string username, string password, string confirmPassword)
        {
            if (!_emailValidator.IsValidEmail(email))
            {
                throw new ValidationException("invalid email format");
            }

            if (!_passwordValidator.IsPasswordLongEnough(password))
            {
                throw new ValidationException("password too short (< 8)");
            }

            var (isComplex, errors) = _passwordValidator.IsPasswordComplexEnough(password);
            if (!isComplex)
            {
                throw new ValidationException("password not complex enough: " + string.Join(", ", errors));
            }

            if (!_passwordValidator.DoPasswordsMatch(password, confirmPassword))
            {
                throw new ValidationException("passwords do not match");
            }

            if (_context.Users.Any(u => u.Email == email))
            {
                throw new ValidationException("email already in use");
            }

            if (_context.Users.Any(u => u.Username == username))
            {
                throw new ValidationException("username already in use");
            }

            // must replace with PBKDF2 in a new version
            string hashedPassword = BCrypt.Net.BCrypt.EnhancedHashPassword(password, 13);


            try
            {
                _context.Users.Add(new User
                {
                    Email = email,
                    Username = username,
                    PasswordHash = hashedPassword
                });

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("error saving user to database: " + ex.Message);
            }
        }
    }
}
