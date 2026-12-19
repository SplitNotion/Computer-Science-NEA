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

namespace TypingImprovementProgram.Forms.MainPages
{
    public partial class StatisticsPage : UserControl
    {
        DatabaseManager databaseManager = new DatabaseManager();
        private int userID;
        private string currentChart = "NetWPM";
        private DataTable userStats;

        public StatisticsPage(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            this.userStats = databaseManager.GetUserPreviousTests(userID);
            RefreshStatistics();
        }

        private void RefreshStatistics()
        {
            double averageWPM = 0.0;
            double bestWPM = 0.0;
            double averageAccuracy = 0.0;


            databaseManager.GetUserStatistics(userID, out averageWPM, out bestWPM, out averageAccuracy, out _);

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

        private void GetLatestProblemLetttersandBigrams()
        {
            var fetchedProblemData = databaseManager.GetLatestUserLetterBigramProblems(userID);

            int total = 0;
            string problemLetters = "";
            foreach (var problemLetter in fetchedProblemData.currentProblemLetters.Keys)
            {
                if (total > 15)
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
            foreach (var problemBigram in fetchedProblemData.currentProblemBigrams.Keys)
            {
                if (total > 15)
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
