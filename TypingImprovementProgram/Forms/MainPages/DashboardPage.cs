using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Forms
{
    public partial class DashboardPage : UserControl
    {
        DatabaseManager databaseManager = new DatabaseManager();

        public DashboardPage(int userID)
        {
            InitializeComponent();
            databaseManager.GetAccountDetails(userID, out string username);
            lblWelcomeUser.Text = $"Welcome, {username}!";
            PopulateDashboardData(userID);
            this.Paint += DrawSectionBorders;

        }

        private void PopulateDashboardData(int userID)
        {
            databaseManager.GetUserStatistics(userID, out double averageWPM, out double bestWPM, out double averageAccuracy, out int numberOfTests);
            lblAverageWPM.Text = averageWPM.ToString();
            lblBestWPM.Text = bestWPM.ToString();
            lblAverageAccuracy.Text = averageAccuracy.ToString() + "%";
            lblTestsCompleted.Text = numberOfTests.ToString();



            databaseManager.GetLatestTestStatistics(userID, out DateTime testDate, out string difficulty, out double netWPM, out double accuracy, out int totalWordsTyped, out double bestAccuracy);
            lblTestDate.Text = testDate.ToString();
            lblLatestAccuracy.Text = accuracy.ToString() + "% Accuracy";
            lblLatestWPM.Text = netWPM.ToString() + " WPM";
            lblLatestDifficulty.Text = difficulty.ToString() + " Difficulty";
            lblBestAccuracy.Text = bestAccuracy.ToString() + "%";
            lblTotalWordsTyped.Text = totalWordsTyped.ToString();

        }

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
