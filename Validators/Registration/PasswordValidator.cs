namespace FeedBackend.Validators.Registration
{
    public interface IPasswordValidator
    {
        bool IsPasswordLongEnough(string password);
        (bool, List<string>) IsPasswordComplexEnough(string password);
        bool DoPasswordsMatch(string password, string confirmPassword);
    }
    public class PasswordValidator : IPasswordValidator
    {
        public bool IsPasswordLongEnough(string password)
        {
            return password.Length >= 8;
        }

        public (bool, List<string>) IsPasswordComplexEnough(string password)
        {
            List<string> errors = new List<string>();


            bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c)) hasUpper = true;
                else if (char.IsLower(c)) hasLower = true;
                else if (char.IsDigit(c)) hasDigit = true;
                else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                if (hasUpper && hasLower && hasDigit && hasSpecial)
                    break;
            }

            if (!hasUpper) errors.Add("Password must contain at least one uppercase letter.");
            if (!hasLower) errors.Add("Password must contain at least one lowercase letter.");
            if (!hasDigit) errors.Add("Password must contain at least one digit.");
            if (!hasSpecial) errors.Add("Password must contain at least one special character.");

            return (errors.Count == 0, errors);


        }

        public bool DoPasswordsMatch(string password, string confirmPassword)
        {
            return password == confirmPassword;
        }


    }
}
