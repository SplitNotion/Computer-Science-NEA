using TypingImprovementProgram.Algorithms.UserManagement;
using TypingImprovementProgram.Forms.SetupPages;

namespace TypingImprovementProgram.Forms.LoginPages
{
    // This class is used to manage the account login feature of the system.
    // It allows the user to input their personal details into the textboxes, and login into their own account, provided their details are correct. 
    public partial class LoginDisplay : UserControl
    {
        public event EventHandler IfCreateAccountClicked;

        public int UserID { get; private set; }
        public bool BaselineCompleted { get; private set; }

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

        // method which manages user login
        private void btnSignIn_Click(object sender, EventArgs e)
        {
            string username = textBoxLoginUsername.Text.Trim();
            string password = textBoxLoginPassword.Text.Trim();

            // validates whether the inputted textbox fields are valid
            if (LoginValidator(username, password))
            {
                if (!BaselineCompleted)
                {
                    BaselineTestForm baselineTestForm = new BaselineTestForm(UserID);
                    baselineTestForm.Show();
                    this.FindForm().Hide();
                }

                else
                {
                    MainPagesForm mainPagesForm = new MainPagesForm(UserID);
                    mainPagesForm.Show();
                    this.FindForm().Hide();
                }
            }
        }

        // method which validates the details inputted into the login page textboxes, whilst also retrieving the user's ID and whether they have completed the baseline test on successful login
        private bool LoginValidator(string username, string password)
        {
            string validationResult = AccountValidator.AccountLoginValidator(username, password, out Models.User userData);

            if (validationResult != "Successful Login!")
            {
                MessageBox.Show(validationResult, "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                return false;
            }
            else
            {
                this.UserID = userData.UserID;
                this.BaselineCompleted = userData.BaselineCompleted;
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
