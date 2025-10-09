namespace FeedBackend.Validators.Registration
{
    public interface IEmailValidator
    {
        bool IsValidEmail(string email);
    }
    public class EmailValidator : IEmailValidator
    {
        public bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
