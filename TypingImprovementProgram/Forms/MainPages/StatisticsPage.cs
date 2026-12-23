using System.Data;
using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Forms.MainPages
{
    // This class allows the user to view their general test statistics over the full period of time that they have been using the application.
    // It does this through displaying a chart, which can be switched between WPM and Accuracy over Time, as well as their most recent Problem Letters and Bigrams.
    // Above the chart, it also displays individual metrics such as Average/Best WPM as well as Average Accuracy.
    public partial class StatisticsPage : UserControl
    {
        private const int MaxProblemsDisplayed = 15;

        private readonly int userID;
        private string currentChart = "NetWPM";
        private readonly DataTable userStats;

        public StatisticsPage(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            this.userStats = DatabaseManager.GetUserPreviousTests(userID);
            RefreshStatistics();
        }

        // method which updates the user's general test statistics at the top of the page
        private void RefreshStatistics()
        {
            double averageWPM = 0.0;
            double bestWPM = 0.0;
            double averageAccuracy = 0.0;

            DatabaseManager.GetUserStatistics(userID, out averageWPM, out bestWPM, out averageAccuracy, out _);

            lblAverageWPMValue.Text = averageWPM.ToString();
            lblBestWPMValue.Text = bestWPM.ToString();
            lblAverageAccuracyValue.Text = averageAccuracy.ToString() + "%";

            DisplayWPMChart();
            GetLatestProblemLetttersandBigrams();
        }

        private void DisplayWPMChart()
        {
            chartStatsVisualiser.Series[0].Points.Clear();
            foreach (DataRow row in userStats.Rows.Cast<DataRow>().Reverse())
            {
                DateTime testDate = Convert.ToDateTime(row["TestDate"]);
                double netWPM = Convert.ToDouble(row["NetWPM"]);
                int pointIndex = chartStatsVisualiser.Series[0].Points.AddXY(testDate, netWPM);
                chartStatsVisualiser.Series[0].Points[pointIndex].AxisLabel = testDate.ToString("dd/MM HH:mm");
            }
            chartStatsVisualiser.ChartAreas[0].AxisY.Title = "Net Words Per Minute";
            chartStatsVisualiser.Series[0].Color = Color.Blue;
        }

        private void DisplayAccuracyChart()
        {
            chartStatsVisualiser.Series[0].Points.Clear();
            foreach (DataRow row in userStats.Rows.Cast<DataRow>().Reverse())
            {
                DateTime testDate = Convert.ToDateTime(row["TestDate"]);
                double Accuracy = Convert.ToDouble(row["Accuracy"]);
                int pointIndex = chartStatsVisualiser.Series[0].Points.AddXY(testDate, Accuracy);
                chartStatsVisualiser.Series[0].Points[pointIndex].AxisLabel = testDate.ToString("dd/MM HH:mm");
            }
            chartStatsVisualiser.ChartAreas[0].AxisY.Title = "Accuracy %";
            chartStatsVisualiser.Series[0].Color = Color.OrangeRed;
        }

        // method which allows the user to change the chart displayed
        private void btnChangeChart_Click(object sender, EventArgs e)
        {
            if (currentChart == "NetWPM")
            {
                DisplayAccuracyChart();
                currentChart = "Accuracy";
            }
            else
            {
                DisplayWPMChart();
                currentChart = "NetWPM";
            }
        }

        // method which requests and displays the user's Problem Letters and Bigrams from their most recent test
        private void GetLatestProblemLetttersandBigrams()
        {
            var fetchedProblemData = DatabaseManager.GetLatestUserLetterBigramProblems(userID);

            int total = 0;
            string problemLetters = "";
            foreach (var problemLetter in fetchedProblemData.currentProblemLetters.Keys.Concat(fetchedProblemData.previousProblemLetters.Keys).Concat(fetchedProblemData.oldestProblemLetters.Keys).Distinct())
            {
                if (total > MaxProblemsDisplayed)
                {
                    break;
                }
                else
                {
                    problemLetters = problemLetters + problemLetter + "    ";
                    total++;
                }
            }

            total = 0;
            string problemBigrams = "";
            foreach (var problemBigram in fetchedProblemData.currentProblemBigrams.Keys.Concat(fetchedProblemData.previousProblemBigrams.Keys).Concat(fetchedProblemData.oldestProblemBigrams.Keys).Distinct())
            {
                // prevents there from being 
                if (total > MaxProblemsDisplayed)
                {
                    break;
                }
                else
                {
                    problemBigrams = problemBigrams + problemBigram + "    ";
                    total++;
                }
            }

            lblCurrentProblemLetters.Text = problemLetters;
            lblCurrentProblemBigrams.Text = problemBigrams;
        }
    }
}
