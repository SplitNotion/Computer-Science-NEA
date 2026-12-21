using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TypingImprovementProgram.Database;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TypingImprovementProgram.Algorithms.UserManagement
{
    internal static class AccountValidator
    {
        public static bool AccountCreationValidator(string username, string password, string confirmPassword)
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(username))
            {
                errors.Add("   Username has been left blank!");
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                errors.Add("   Password has been left blank!");
            }
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                errors.Add("   Confirm Password has been left blank!");
            }

            // errors displayed at this point prevents full algorithm from being completed unnecessarily and prevents message box overload.
            if (errors.Count > 0)
            {
                return DisplayPossibleErrors(errors);
            }

            errors.AddRange(ValidateUsername(username));
            errors.AddRange(ValidatePassword(password));

            if (password != confirmPassword)
            {
                errors.Add("   Password and Confirm Password inputs must match!");
            }

            return DisplayPossibleErrors(errors);
        }

        public static bool UsernameChangeValidator(string currentUsername, string newUsername, string confirmUsername)
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(currentUsername))
            {
                errors.Add("   Current Username has been left blank!");
            }
            if (string.IsNullOrWhiteSpace(newUsername))
            {
                errors.Add("   New Username has been left blank!");
            }
            if (string.IsNullOrWhiteSpace(confirmUsername))
            {
                errors.Add("   Confirm Username has been left blank!");
            }

            // errors displayed at this point prevents full algorithm from being completed unnecessarily and prevents message box overload.
            if (errors.Count > 0)
            {
                return DisplayPossibleErrors(errors);
            }

            errors.AddRange(ValidateUsername(newUsername));

            if (newUsername != confirmUsername)
            {
                errors.Add("   New Username and Confirm Username inputs must match!");
            }

            if (newUsername == currentUsername)
            {
                errors.Add("   New Username cannot be the same as the current    Username!");
            }

            return DisplayPossibleErrors(errors);
        }

        public static bool PasswordChangeValidator(string currentPassword, string newPassword, string confirmPassword)
        {
            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                errors.Add("   Current Password has been left blank!");
            }
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                errors.Add("   New Password has been left blank!");
            }
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                errors.Add("   Confirm Password has been left blank!");
            }

            // errors displayed at this point prevents full algorithm from being completed unnecessarily and prevents message box overload.
            if (errors.Count > 0)
            {
                return DisplayPossibleErrors(errors);
            }

            errors.AddRange(ValidatePassword(newPassword));

            if (newPassword != confirmPassword)
            {
                errors.Add("   New Password and Confirm Password inputs must match!");
            }

            if (newPassword == currentPassword)
            {
                errors.Add("   New Password cannot be the same as the current Password!");
            }

            return DisplayPossibleErrors(errors);
        }

        private static List<string> ValidateUsername(string username)
        {
            List<string> errors = new List<string>();

            if (username.Length < 5)
            {
                errors.Add("   Username must be at least 5 characters long!");
            }
            if (username.Contains(' '))
            {
                errors.Add("   Username must not contain whitepsace!");
            }

            return errors;
        }

        private static List<string> ValidatePassword(string password)
        {
            List<string> errors = new List<string>();

            if (password.Length < 5)
            {
                errors.Add("   Password must be at least 5 characters long!");
            }

            if (!password.Any(char.IsUpper))
            {
                errors.Add("   Password must contain at least one uppercase character!");
            }

            if (!password.Any(c => !char.IsLetterOrDigit(c)))
            {
                errors.Add("   Password must contain at least one special character!");
            }

            return errors;
        }

        private static bool DisplayPossibleErrors(List<string> errors)
        {
            if (errors.Count > 0)
            {
                MessageBox.Show(string.Join("\n", errors), "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return false;
            }
            else
            {
                return true;
            }
        }

        public static string AccountLoginValidator(string username, string password, out int userID, out bool baselineCompleted)
        {
            userID = -1;
            baselineCompleted = false;

            if (string.IsNullOrWhiteSpace(username))
            {
                if (string.IsNullOrEmpty(password))
                {
                    return "Boxes have been left blank!";
                }
                return "Username has been left blank!";
            }

            if (string.IsNullOrEmpty(password))
            {
                return "Password has been left blank";
            }

            Models.User userData = DatabaseManager.GetUserDetailsForLogin(username);

            if (userData == null)
            {
                return "Username not found!";
            }

            if (PasswordHasher.VerifyPassword(password, userData.PasswordHash))
            {
                userID = userData.UserID;
                baselineCompleted = userData.BaselineCompleted;
                return "Successful Login!";
            }
            else
            {
                return "Incorrect Password!";
            }
        }
    }
}