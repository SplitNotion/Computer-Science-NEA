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
    public partial class PreviousTestsPage : UserControl
    {
        private DatabaseManager databaseManager = new DatabaseManager();
        private int userID;

        public PreviousTestsPage(int userID)
        {
            InitializeComponent();
            this.userID = userID;
            RefreshTestHistory();

        }

        private void RefreshTestHistory()
        {
            dataGridViewPreviousTests.AutoGenerateColumns = false;
            dataGridViewPreviousTests.DefaultCellStyle.Font = new Font("Segue UI", 16);
            dataGridViewPreviousTests.DataSource = databaseManager.GetUserPreviousTests(userID);
            dataGridViewPreviousTests.ColumnHeadersHeight = 45;
            //dataGridViewPreviousTests.Rows[0].DefaultCellStyle.BackColor = SystemColors.ControlLight;

        }

        private void btnDeleteLatestTest_Click(object sender, EventArgs e)
        {
            databaseManager.DeleteLatestTest(userID);
            RefreshTestHistory();
        }
    }
}
