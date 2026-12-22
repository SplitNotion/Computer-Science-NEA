namespace TypingImprovementProgram.Forms.LoginPages
{
    // This class houses the LoginDisplay and the SignUpDisplay, and hence allows the user to either create an account or login to an existing account.
    // This class opens automatically when the program launches, or if the user signs-out of their account.
    public partial class LoginPageForm : Form
    {
        public LoginPageForm()
        {
            InitializeComponent();

            LoginDisplay loginDisplay = new LoginDisplay();

            loginDisplay.IfCreateAccountClicked += CreateAccountClicked;

            ShowScreen(loginDisplay);
        }

        public LoginPageForm(bool tableCreated)
        {
            InitializeComponent();

            LoginDisplay loginDisplay = new LoginDisplay();

            loginDisplay.IfCreateAccountClicked += CreateAccountClicked;

            ShowScreen(loginDisplay);

            // displays a message to the user if the database tables are being created and forcfully exits the program. This prevents errors when accessing tables with no data.
            this.Shown += (s, e) =>
            {
                if (tableCreated)
                {
                    MessageBox.Show("   Application Closing. Database tables are initialising! Please restart.", "WARNING!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Exit();
                }
            };
        }

        private void CreateAccountClicked(object sender, EventArgs e)
        {
            SignupDisplay signupDisplay = new SignupDisplay();

            signupDisplay.IfReturnClicked += ReturnClicked;

            ShowScreen(signupDisplay);
        }

        private void ReturnClicked(object sender, EventArgs e)
        {
            LoginDisplay loginDisplay = new LoginDisplay();

            loginDisplay.IfCreateAccountClicked += CreateAccountClicked;

            ShowScreen(loginDisplay);
        }

        public void ShowScreen(UserControl screen)
        {
            panelLoginPage.Controls.Clear();
            screen.Dock = DockStyle.Fill;
            panelLoginPage.Controls.Add(screen);
            screen.Focus();
        }

        private void LoginPageForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
