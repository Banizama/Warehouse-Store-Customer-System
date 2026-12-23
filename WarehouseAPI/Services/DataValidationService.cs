using System.Text.RegularExpressions;
using WarehouseAPI.Dtos;

namespace WarehouseAPI.Services
{
    public class DataValidationService
    {
        private static bool EmailIsValid(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return false;
            }
            string pattern = @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$";

            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }

        public static List<string> InputIsValid(string password, string username, string email)
        {
            List<string> errors = new();

            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                errors.Add("Password cannot be less then 8 symbols");
            }
            if (!password.Any(char.IsUpper) || !password.Any(char.IsLower))
            {
                errors.Add("Password must contain upper and lower case");
            }
            if (!password.Any(char.IsDigit))
            {
                errors.Add("Password must contain numbers");
            }
            if (password.Contains(username))
            {
                errors.Add("Password must not contain username");
            }
            if (password.Contains(email))
            {
                errors.Add("Passwrod must not contain email");
            }
            if (!EmailIsValid(email))
            {
                errors.Add("Email is not valid");
            }
;           return errors;
        }
    }
}
