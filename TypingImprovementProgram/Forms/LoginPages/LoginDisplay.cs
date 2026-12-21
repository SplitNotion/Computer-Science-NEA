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
using TypingImprovementProgram.Forms.MainPages;
using TypingImprovementProgram.Forms.SetupPages;

namespace TypingImprovementProgram.Forms.LoginPages
{
    public partial class LoginDisplay : UserControl
    {
        public event EventHandler IfCreateAccountClicked;
        DatabaseManager databaseManager = new DatabaseManager();

        public int userID { get; private set; }
        public bool baselineCompleted { get; private set; }

        public LoginDisplay()
        {
            InitializeComponent();

            textBoxLoginPassword.PasswordChar = '*';
            lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            textBoxLoginUsername.KeyDown += CapsLockChecker;
            textBoxLoginPassword.KeyDown += CapsLockChecker;
        }

        private void btnCreateAccount_Click(object sender, EventArgs e)
        {
            IfCreateAccountClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = textBoxLoginUsername.Text.Trim();
            string password = textBoxLoginPassword.Text.Trim();

            bool valid = false;
            valid = LoginValidator(username, password);

            if (valid)
            {
                if (!baselineCompleted)
                {
                    BaselineTestForm baselineTestForm = new BaselineTestForm(userID);
                    baselineTestForm.Show();
                    this.FindForm().Hide();
                }

                else
                {
                    MainPagesForm mainPagesForm = new MainPagesForm(userID);
                    mainPagesForm.Show();
                    this.FindForm().Hide();
                }
            }
        }

        // validates the details inputted into the login page textboxes, whilst also retrieving the user's ID and whether they have completed the baseline test on successful login
        private bool LoginValidator(string username, string password)
        {
            string validationResult = AccountValidator.AccountLoginValidator(username, password, out int userID, out bool baselineCompleted);

            if (validationResult != "Successful Login!")
            {
                MessageBox.Show(validationResult, "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return false;
            }
            else
            {
                this.userID = userID;
                this.baselineCompleted = baselineCompleted;
                return true;
            }
        }

        private void checkboxViewPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkboxViewPassword.Checked == true)
            {
                textBoxLoginPassword.PasswordChar = '\0';
            }
            else
            {
                textBoxLoginPassword.PasswordChar = '*';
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
