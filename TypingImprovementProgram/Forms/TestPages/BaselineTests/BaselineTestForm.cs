namespace TypingImprovementProgram.Forms.SetupPages
{
    //  The main form class which houses the BaselineTestPage screen and hence all three indivdual baseline tests. It also houses the IntroductionPage.
    //  It primarily manages the visibility of the screen, including opening and closing events.
    public partial class BaselineTestForm : Form
    {
        private readonly int userID = 0;

        public BaselineTestForm(int userID)
        {
            InitializeComponent();

            this.userID = userID;

            IntroductionPage introductionPage = new IntroductionPage();
            introductionPage.IfIntroductionAcceptClicked += IntroductionAcceptClicked;

            ShowScreen(introductionPage); 
        }

        public void ShowScreen(UserControl screen)
        {
            panelScreen.Controls.Clear();
            screen.Dock = DockStyle.Fill;
            panelScreen.Controls.Add(screen);
            screen.Focus();
        }

        private void IntroductionAcceptClicked(object sender, EventArgs e)
        {
            ShowScreen(new BaselineTestPage(userID));
        }

        // if the screen is forcibly closed, close the whole form
        private void BaselineTestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
