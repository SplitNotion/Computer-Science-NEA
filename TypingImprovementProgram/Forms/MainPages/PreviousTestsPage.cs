using TypingImprovementProgram.Database;

namespace TypingImprovementProgram.Forms.MainPages
{
    // This class allows the user to view the statistics for all previous tests they have completed.
    // This class also allows the user to delete their latest test, one at a time, not including Baseline Tests, so they may remove any 'bad' tests which they would like to prevent the algorithm from using the results of.
    public partial class PreviousTestsPage : UserControl
    {
        private readonly int userID;

        public PreviousTestsPage(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            RefreshTestHistory();
        }

        // method which refreshes the entire list of tests when screen is opened or the DeleteLatestTest button is clicked
        private void RefreshTestHistory()
        {
            dataGridViewPreviousTests.AutoGenerateColumns = false;
            dataGridViewPreviousTests.DefaultCellStyle.Font = new Font("Segue UI", 16);
            dataGridViewPreviousTests.DataSource = DatabaseManager.GetUserPreviousTests(userID);
            dataGridViewPreviousTests.ColumnHeadersHeight = 45;
        }

        private void btnDeleteLatestTest_Click(object sender, EventArgs e)
        {
            DatabaseManager.DeleteLatestTest(userID);
            RefreshTestHistory();
        }
    }
}
