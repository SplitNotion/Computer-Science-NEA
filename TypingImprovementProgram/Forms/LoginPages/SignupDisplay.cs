using TypingImprovementProgram.Algorithms.UserManagement;
using TypingImprovementProgram.Database;
using TypingImprovementProgram.Forms.SetupPages;


namespace TypingImprovementProgram.Forms.LoginPages
{
    // This class is used to manage the account creation feature of the system. It allows the user to input relevant account data, such as a username, password and password confirmation.
    // This is then validated and if valid, then a new account is created and the user is sent to begin the Baseline Tests.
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

        // method which manages the creation of new user accounts
        private void btnCreateUserAccount_Click(object sender, EventArgs e)
        {
            string username = textBoxSignUpUsername.Text.Trim();
            string password = textboxSignUpPassword.Text.Trim();
            string confirmPassword = textBoxReenterPassword.Text.Trim();

            // if textbox inputs are valid, and the account doesn't already exist, then a new user account is created, added to the database, and baseline test is initated
            if (AccountValidator.AccountCreationValidator(username, password, confirmPassword))
            {
                int userID = DatabaseManager.InsertNewUserAccount(username, PasswordHasher.HashPassword(password));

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

        // checks after each keypress if Capslock button has been pressed, so that a warning display may appear/disappear
        public void CapsLockChecker(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.CapsLock)
            {
                lblCapsLockOnWarning.Visible = Control.IsKeyLocked(Keys.CapsLock);
            }
        }
    }
}
