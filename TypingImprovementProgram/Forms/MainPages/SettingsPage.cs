using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TypingImprovementProgram.Algorithms.UserManagement;
using TypingImprovementProgram.Database;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TypingImprovementProgram.Forms.MainPages
{
    public partial class SettingsPage : UserControl
    {
        DatabaseManager databaseManager = new DatabaseManager();
        private int userID;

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

        private void ShowUserAccountDetails(int userID)
        {
            lblUserID.Text = $"Your UserID = {userID}";
            databaseManager.GetAccountDetails(userID, out string username);
            lblUsername.Text = $"Your Username = {username}";
        }

        private void btnUpdateUsername_Click(object sender, EventArgs e)
        {
            bool valid = false;
            valid = AccountValidator.UsernameChangeValidator(textBoxCurrentUsername.Text, textBoxNewUsername.Text, textBoxConfirmUsername.Text);
            if (valid)
            {
                if (databaseManager.VerifyUsername(userID, textBoxCurrentUsername.Text))
                {
                    databaseManager.ChangeUsername(userID, textBoxConfirmUsername.Text);
                    MessageBox.Show("Username updated!", "", MessageBoxButtons.OK);
                }
                else
                {
                    MessageBox.Show("   Current Username is incorrect!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
            }

        }

        private void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            bool valid = false;
            valid = AccountValidator.PasswordChangeValidator(textBoxCurrentPassword.Text, textBoxNewPassword.Text, textBoxConfirmPassword.Text);

            if (valid)
            {
                if (databaseManager.VerifyPassword(userID, textBoxCurrentPassword.Text))
                {
                    databaseManager.ChangePassword(userID, PasswordHasher.HashPassword(textBoxNewPassword.Text));
                    MessageBox.Show("Password updated!", "", MessageBoxButtons.OK);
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

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {

        }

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
