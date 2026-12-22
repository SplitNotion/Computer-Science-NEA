using TypingImprovementProgram.Forms.LoginPages;
using TypingImprovementProgram.Forms.MainPages;

namespace TypingImprovementProgram.Forms
{
    // This class houses all the screens on the MainPages Form. This is the main interface which the user interacts with, other than the individual test screens and the Login/Signup screen.
    // It also contains each individual click event for the buttons sidebar on the screen, and performs the tasks associated with changing screen.
    // It also allows the user to signout of their account back into the LoginPageForm.
    public partial class MainPagesForm : Form
    {
        private readonly int userID;

        public MainPagesForm(int userID)
        {
            InitializeComponent();
            this.userID = userID;

            foreach (Control control in flowLayoutPanel1.Controls)
            {
                if (control is Button btn)
                {
                    btn.Margin = new Padding(0, 10, 0, 10);
                    btn.Height = 75;
                }
            }
            panelContent.Controls.Clear();
            DashboardPage dashboardPage = new DashboardPage(userID);
            panelContent.Controls.Add(dashboardPage);
        }

        // open dashboard page button click event
        private void btnSidebarDashboard_Click(object sender, EventArgs e) 
        {
            panelContent.Controls.Clear();
            DashboardPage dashboardPage = new DashboardPage(userID);
            dashboardPage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(dashboardPage);
            lblPageName.Text = "Dashboard";
        }

        // open practice button click event
        private void btnSidebarPractice_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            PracticePage practicePage = new PracticePage(userID);
            practicePage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(practicePage);
            lblPageName.Text = "Practice";
        }

        // open statistics page button event
        private void btnSidebarStatistics_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            StatisticsPage statsPage = new StatisticsPage(userID);
            statsPage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(statsPage);
            lblPageName.Text = "Statistics";
        }

        // open previous tests page button event
        private void btnSidebarPrevTests_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            PreviousTestsPage prevTestsPage = new PreviousTestsPage(userID);
            prevTestsPage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(prevTestsPage);
            lblPageName.Text = "Previous Tests";
        }

        // open help page button event
        private void btnSidebarHelp_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            HelpPage helpPage = new HelpPage();
            helpPage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(helpPage);
            lblPageName.Text = "Help";
        }

        // open settings page button event
        private void btnSidebarSettings_Click(object sender, EventArgs e)
        {
            panelContent.Controls.Clear();
            SettingsPage settingsPage = new SettingsPage(userID);
            settingsPage.Dock = DockStyle.Fill;
            panelContent.Controls.Add(settingsPage);
            lblPageName.Text = "Settings";
        }

        // method which allows the user to signout of their account and exit to the login page
        private void btnSidebarSignout_Click(object sender, EventArgs e)
        {
            DialogResult userSelection = MessageBox.Show("   Are you sure you want to sign out?", "WARNING", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (DialogResult.OK == userSelection)
            {
                this.FindForm().Hide();
                LoginPageForm loginPageForm = new LoginPageForm();
                loginPageForm.Show();
            }
            else
            {
                return;
            }
        }

        // if the screen is forcibly closed, close the whole form
        private void MainPagesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
