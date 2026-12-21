using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TypingImprovementProgram.Algorithms.UserManagement;
using TypingImprovementProgram.Database;
using TypingImprovementProgram.Forms.SetupPages;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TypingImprovementProgram.Forms.LoginPages
{
    public partial class SignupDisplay : UserControl
    {

        public event EventHandler IfReturnClicked;

        public SignupDisplay()
        {
            InitializeComponent();
            textboxSignUpPassword.PasswordChar = '*';
            textBoxReenterPassword.PasswordChar = '*';
            lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);

            textBoxSignUpUsername.KeyDown += CapsLockChecker;
            textboxSignUpPassword.KeyDown += CapsLockChecker;
            textBoxReenterPassword.KeyDown += CapsLockChecker;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            IfReturnClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnCreateUserAccount_Click(object sender, EventArgs e)
        {
            string username = textBoxSignUpUsername.Text.Trim();
            string password = textboxSignUpPassword.Text.Trim();
            string confirmPassword = textBoxReenterPassword.Text.Trim();

            bool valid = false;
            valid = AccountValidator.AccountCreationValidator(username, password, confirmPassword);

            // if textbox inputs are valid, then a new user account is created, added to the database, and baseline test is initated
            if (valid)
            {
                DatabaseManager databaseManager = new DatabaseManager();
                int userID = databaseManager.InsertNewUserAccount(username, PasswordHasher.HashPassword(password));
                //int userID = databaseManager.InsertNewUserAccount(username, password);

                if (userID != -1)
                {
                    this.FindForm().Hide();
                    BaselineTestForm baselineTestForm = new BaselineTestForm(userID);
                    baselineTestForm.Show();
                }

                else
                {
                    MessageBox.Show("   Username already exists!", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void checkboxViewPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxViewPassword.Checked == true)
            {
                textboxSignUpPassword.PasswordChar = '\0';
            }
            else
            {
                textboxSignUpPassword.PasswordChar = '*';
            }
        }

        private void checkboxViewReenterPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxViewReenterPassword.Checked == true)
            {
                textBoxReenterPassword.PasswordChar = '\0';
            }
            else
            {
                textBoxReenterPassword.PasswordChar = '*';
            }
        }

        public void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }
    }
}
