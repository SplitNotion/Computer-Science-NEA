namespace TypingImprovementProgram.Forms.SetupPages
{
    // This form contains the PracticeTestPage user control. It is primarily responsible for displaying all relevant data regarding the custom practice tests which are generated on request by the user.
    // This would be after they have completed the initial baseline test.
    public partial class PracticeTestForm : Form
    {
        private readonly int userID;

        public PracticeTestForm(int userID, string difficulty, int testTiming, int testWords)
        {
            InitializeComponent();
            this.userID = userID;

            practiceTestPage1.InitialiseTest(difficulty, testTiming, testWords, userID);

            ShowScreen(practiceTestPage1);
        }

        public void ShowScreen(UserControl screen)
        {
            panelScreen.Controls.Clear();
            screen.Dock = DockStyle.Fill;
            panelScreen.Controls.Add(screen);
            screen.Focus();
        }

        private void PracticeTestForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.FindForm().Hide();
            MainPagesForm mainPagesForm = new MainPagesForm(userID);
            mainPagesForm.Show();
        }
    }
}
