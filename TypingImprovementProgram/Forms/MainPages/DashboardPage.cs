using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Forms
{
    // This class houses the DashboardPage. The purpose of this page is be a 'Welcome Screen' for the user.
    // It's also to allow the user to view their general statistics and achievements at a glance, including the statistics of their latest test.
    public partial class DashboardPage : UserControl
    {
        public DashboardPage(int userID)
        {
            InitializeComponent();
            DatabaseManager.GetAccountUsername(userID, out string username);
            lblWelcomeUser.Text = $"Welcome, {username}!";
            PopulateDashboardData(userID);
            this.Paint += DrawSectionBorders;
        }

        // updates each label on the dashboard page with the latest data from the database regarding the user's data
        private void PopulateDashboardData(int userID)
        {
            DatabaseManager.GetUserStatistics(userID, out double averageWPM, out double bestWPM, out double averageAccuracy, out int numberOfTests);
            lblAverageWPM.Text = $"Average WPM:\n{averageWPM.ToString()}";
            lblBestWPM.Text = $"Best WPM:\n{bestWPM.ToString()}";
            lblAverageAccuracy.Text = $"Average Accuracy:\n{averageAccuracy.ToString()}";
            lblTestsCompleted.Text = $"Tests Completed:\n{numberOfTests.ToString()}";


            DatabaseManager.GetLatestTestStatistics(userID, out DateTime testDate, out string difficulty, out double netWPM, out double accuracy, out int totalWordsTyped, out double bestAccuracy);
            lblTestDate.Text = testDate.ToString();
            lblLatestAccuracy.Text = accuracy.ToString() + "% Accuracy";
            lblLatestWPM.Text = netWPM.ToString() + " WPM";
            lblLatestDifficulty.Text = difficulty.ToString() + " Difficulty";
            lblBestAccuracy.Text = $"Best Accuracy:\n{bestAccuracy.ToString()}%";
            lblTotalWordsTyped.Text = $"Total Words Typed:\n{totalWordsTyped.ToString()}";

        }

        // draws borders around the three individual sections of the dashboard page
        private void DrawSectionBorders(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            using (Pen pen = new Pen(Color.Black, 4))
            {
                g.DrawRectangle(pen, 7, 160, 1300, 160); // upper section
                g.DrawRectangle(pen, 7, 400, 1300, 160); // middle section
                g.DrawRectangle(pen, 7, 630, 1300, 160); // lower section

            }
        }
    }
}
