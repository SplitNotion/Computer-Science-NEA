namespace TypingImprovementProgram.Forms.SetupPages
{
    //  The main form class which houses the PracticeTestPage screen, and respective test results. It primarily manages the visibility of the screen, including opening and closing events.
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
