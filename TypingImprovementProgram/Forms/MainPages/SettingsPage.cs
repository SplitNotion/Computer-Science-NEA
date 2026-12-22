using TypingImprovementProgram.Algorithms.UserManagement;
using TypingImprovementProgram.Database;
using TypingImprovementProgram.Forms.LoginPages;

namespace TypingImprovementProgram.Forms.MainPages
{
    // This class houses the features which allow the user to view their userID and username, as well as the option to change their username and/or password. It also allows them to delete their account.
    // This class is the central manager for the verification of the user's inputs, as it outsources its requests to other classes in the system and uses the returned data to decide whether to execute the updates.
    public partial class SettingsPage : UserControl
    {
        private readonly int userID;

        public SettingsPage(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            ShowUserAccountDetails(userID);

            this.Focus();
            lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);

            textBoxCurrentUsername.KeyDown += CapsLockChecker;
            textBoxNewUsername.KeyDown += CapsLockChecker;
            textBoxConfirmUsername.KeyDown += CapsLockChecker;

            textBoxCurrentPassword.KeyDown += CapsLockChecker;
            textBoxNewPassword.KeyDown += CapsLockChecker;
            textBoxConfirmPassword.KeyDown += CapsLockChecker;

            textBoxCurrentPassword.PasswordChar = '*';
            textBoxNewPassword.PasswordChar = '*';
            textBoxConfirmPassword.PasswordChar = '*';
        }

        // method which updates the user's account details at the top of the screen
        private void ShowUserAccountDetails(int userID)
        {
            lblUserID.Text = $"Your UserID = {userID}";
            DatabaseManager.GetAccountUsername(userID, out string username);
            lblUsername.Text = $"Your Username = {username}";
        }


        // method which requests the validation of the inputted textboxes (such as empty text boxes, invalid username etc.), and that the inputted data matches the database data
        // if successful, requests the DatabaseManager class to update the username
        private void btnUpdateUsername_Click(object sender, EventArgs e)
        {
            if (AccountValidator.UsernameChangeValidator(textBoxCurrentUsername.Text, textBoxNewUsername.Text, textBoxConfirmUsername.Text))
            {
                if (DatabaseManager.VerifyUsername(userID, textBoxCurrentUsername.Text))
                {
                    DatabaseManager.ChangeUsername(userID, textBoxConfirmUsername.Text);
                    MessageBox.Show("Username updated!", "", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("   Current Username is incorrect!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }

            textBoxCurrentUsername.Clear();
            textBoxNewUsername.Clear();
            textBoxConfirmUsername.Clear();
        }

        // method which requests the validation of the inputted textboxes (such as empty text boxes, invalid password etc.), and that the inputted data matches the database data
        // if successful, requests the DatabaseManager class to update the password (includes Hashing)
        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            if (AccountValidator.PasswordChangeValidator(textBoxCurrentPassword.Text, textBoxNewPassword.Text, textBoxConfirmPassword.Text))
            {
                if (DatabaseManager.VerifyPassword(userID, textBoxCurrentPassword.Text))
                {
                    DatabaseManager.ChangePassword(userID, PasswordHasher.HashPassword(textBoxNewPassword.Text));
                    MessageBox.Show("   Password updated!", "SUCCESS", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("   Current Password is incorrect!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }

            textBoxCurrentPassword.Clear();
            textBoxNewPassword.Clear();
            textBoxConfirmPassword.Clear();
        }


        // method which requests the deletion of the user's account, alongside all relevant user data, by the DatabaseManager class, after confirming with the user their intention
        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            DialogResult userSelection = MessageBox.Show("   Are you sure you want to delete your account? This is a\n   permanent action.", "WARNING", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (DialogResult.Yes == userSelection)
            {
                if (DatabaseManager.DeleteUserAccount(userID))
                {
                    MessageBox.Show("   Account Successfully Deleted.", "SUCCESS", MessageBoxButtons.OK);
                    this.FindForm().Hide();
                    LoginPageForm loginPageForm = new LoginPageForm();
                    loginPageForm.Show();
                }
                else
                {
                    MessageBox.Show("   Account Deletion Unsuccessful!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }
        }

        // checks after each keypress if Capslock button has been pressed, so that a warning display may appear/disappear
        public void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }

        private void checkBoxViewCurrentPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxViewCurrentPassword.Checked == true)
            {
                textBoxCurrentPassword.PasswordChar = '\0';
            }
            else
            {
                textBoxCurrentPassword.PasswordChar = '*';
            }
        }

        private void checkBoxViewNewPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxViewNewPassword.Checked == true)
            {
                textBoxNewPassword.PasswordChar = '\0';
            }
            else
            {
                textBoxNewPassword.PasswordChar = '*';
            }
        }

        private void checkBoxViewConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxViewConfirmPassword.Checked == true)
            {
                textBoxConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                textBoxConfirmPassword.PasswordChar = '*';
            }
        }
    }
}
