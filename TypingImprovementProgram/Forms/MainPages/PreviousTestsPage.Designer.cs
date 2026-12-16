namespace TypingImprovementProgram.Forms.MainPages
{
    partial class PreviousTestsPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PreviousTestsPage));
            dataGridViewPreviousTests = new DataGridView();
            columnType = new DataGridViewTextBoxColumn();
            columnDifficulty = new DataGridViewTextBoxColumn();
            columnNetWPM = new DataGridViewTextBoxColumn();
            columnRawWPM = new DataGridViewTextBoxColumn();
            columnAccuracy = new DataGridViewTextBoxColumn();
            columnTotalMistakes = new DataGridViewTextBoxColumn();
            columnTotalWords = new DataGridViewTextBoxColumn();
            columnDuration = new DataGridViewTextBoxColumn();
            columnTestDate = new DataGridViewTextBoxColumn();
            btnDeleteLatestTest = new Button();
            lblTestDifficultyNote = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPreviousTests).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewPreviousTests
            // 
            dataGridViewPreviousTests.AllowUserToAddRows = false;
            dataGridViewPreviousTests.AllowUserToDeleteRows = false;
            dataGridViewPreviousTests.AllowUserToResizeColumns = false;
            dataGridViewPreviousTests.AllowUserToResizeRows = false;
            dataGridViewPreviousTests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridViewPreviousTests.BackgroundColor = SystemColors.ButtonShadow;
            dataGridViewPreviousTests.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridViewPreviousTests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewPreviousTests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPreviousTests.Columns.AddRange(new DataGridViewColumn[] { columnType, columnDifficulty, columnNetWPM, columnRawWPM, columnAccuracy, columnTotalMistakes, columnTotalWords, columnDuration, columnTestDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.WindowText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewPreviousTests.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridViewPreviousTests.Location = new Point(44, 280);
            dataGridViewPreviousTests.MultiSelect = false;
            dataGridViewPreviousTests.Name = "dataGridViewPreviousTests";
            dataGridViewPreviousTests.ReadOnly = true;
            dataGridViewPreviousTests.RowHeadersVisible = false;
            dataGridViewPreviousTests.RowHeadersWidth = 51;
            dataGridViewPreviousTests.RowTemplate.Height = 35;
            dataGridViewPreviousTests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPreviousTests.Size = new Size(1416, 806);
            dataGridViewPreviousTests.TabIndex = 0;
            dataGridViewPreviousTests.TabStop = false;
            // 
            // columnType
            // 
            columnType.DataPropertyName = "TestNote";
            columnType.HeaderText = "TestNote";
            columnType.MinimumWidth = 6;
            columnType.Name = "columnType";
            columnType.ReadOnly = true;
            columnType.Resizable = DataGridViewTriState.True;
            columnType.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnType.Width = 128;
            // 
            // columnDifficulty
            // 
            columnDifficulty.DataPropertyName = "Difficulty";
            columnDifficulty.HeaderText = "Difficulty";
            columnDifficulty.MinimumWidth = 6;
            columnDifficulty.Name = "columnDifficulty";
            columnDifficulty.ReadOnly = true;
            columnDifficulty.Resizable = DataGridViewTriState.True;
            columnDifficulty.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnDifficulty.Width = 130;
            // 
            // columnNetWPM
            // 
            columnNetWPM.DataPropertyName = "NetWPM";
            columnNetWPM.HeaderText = "NetWPM";
            columnNetWPM.MinimumWidth = 6;
            columnNetWPM.Name = "columnNetWPM";
            columnNetWPM.ReadOnly = true;
            columnNetWPM.Resizable = DataGridViewTriState.True;
            columnNetWPM.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnNetWPM.Width = 129;
            // 
            // columnRawWPM
            // 
            columnRawWPM.DataPropertyName = "RawWPM";
            columnRawWPM.HeaderText = "RawWPM";
            columnRawWPM.MinimumWidth = 6;
            columnRawWPM.Name = "columnRawWPM";
            columnRawWPM.ReadOnly = true;
            columnRawWPM.Resizable = DataGridViewTriState.True;
            columnRawWPM.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnRawWPM.Width = 134;
            // 
            // columnAccuracy
            // 
            columnAccuracy.DataPropertyName = "Accuracy";
            columnAccuracy.HeaderText = "Accuracy";
            columnAccuracy.MinimumWidth = 6;
            columnAccuracy.Name = "columnAccuracy";
            columnAccuracy.ReadOnly = true;
            columnAccuracy.Resizable = DataGridViewTriState.True;
            columnAccuracy.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnAccuracy.Width = 126;
            // 
            // columnTotalMistakes
            // 
            columnTotalMistakes.DataPropertyName = "TotalMistakes";
            columnTotalMistakes.HeaderText = "TotalMistakes";
            columnTotalMistakes.MinimumWidth = 6;
            columnTotalMistakes.Name = "columnTotalMistakes";
            columnTotalMistakes.ReadOnly = true;
            columnTotalMistakes.Resizable = DataGridViewTriState.True;
            columnTotalMistakes.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnTotalMistakes.Width = 183;
            // 
            // columnTotalWords
            // 
            columnTotalWords.DataPropertyName = "TotalWords";
            columnTotalWords.HeaderText = "TotalWords";
            columnTotalWords.MinimumWidth = 6;
            columnTotalWords.Name = "columnTotalWords";
            columnTotalWords.ReadOnly = true;
            columnTotalWords.Resizable = DataGridViewTriState.True;
            columnTotalWords.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnTotalWords.Width = 154;
            // 
            // columnDuration
            // 
            columnDuration.DataPropertyName = "TestDuration";
            columnDuration.HeaderText = "TestDuration";
            columnDuration.MinimumWidth = 6;
            columnDuration.Name = "columnDuration";
            columnDuration.ReadOnly = true;
            columnDuration.Resizable = DataGridViewTriState.False;
            columnDuration.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnDuration.Width = 172;
            // 
            // columnTestDate
            // 
            columnTestDate.DataPropertyName = "TestDate";
            columnTestDate.HeaderText = "TestDate";
            columnTestDate.MinimumWidth = 6;
            columnTestDate.Name = "columnTestDate";
            columnTestDate.ReadOnly = true;
            columnTestDate.Resizable = DataGridViewTriState.True;
            columnTestDate.SortMode = DataGridViewColumnSortMode.NotSortable;
            columnTestDate.Width = 124;
            // 
            // btnDeleteLatestTest
            // 
            btnDeleteLatestTest.BackColor = SystemColors.ControlLightLight;
            btnDeleteLatestTest.Font = new Font("Trebuchet MS", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteLatestTest.Location = new Point(1104, 167);
            btnDeleteLatestTest.Name = "btnDeleteLatestTest";
            btnDeleteLatestTest.Size = new Size(356, 88);
            btnDeleteLatestTest.TabIndex = 3;
            btnDeleteLatestTest.Text = "Delete Latest Test";
            btnDeleteLatestTest.UseVisualStyleBackColor = false;
            btnDeleteLatestTest.Click += btnDeleteLatestTest_Click;
            // 
            // lblTestDifficultyNote
            // 
            lblTestDifficultyNote.AutoSize = true;
            lblTestDifficultyNote.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTestDifficultyNote.Location = new Point(44, 167);
            lblTestDifficultyNote.Name = "lblTestDifficultyNote";
            lblTestDifficultyNote.Size = new Size(1017, 93);
            lblTestDifficultyNote.TabIndex = 15;
            lblTestDifficultyNote.Text = resources.GetString("lblTestDifficultyNote.Text");
            // 
            // PreviousTestsPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblTestDifficultyNote);
            Controls.Add(btnDeleteLatestTest);
            Controls.Add(dataGridViewPreviousTests);
            Name = "PreviousTestsPage";
            Size = new Size(1512, 1113);
            ((System.ComponentModel.ISupportInitialize)dataGridViewPreviousTests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridViewPreviousTests;
        private DataGridViewTextBoxColumn columnType;
        private DataGridViewTextBoxColumn columnDifficulty;
        private DataGridViewTextBoxColumn columnNetWPM;
        private DataGridViewTextBoxColumn columnRawWPM;
        private DataGridViewTextBoxColumn columnAccuracy;
        private DataGridViewTextBoxColumn columnTotalMistakes;
        private DataGridViewTextBoxColumn columnTotalWords;
        private DataGridViewTextBoxColumn columnDuration;
        private DataGridViewTextBoxColumn columnTestDate;
        private Button btnDeleteLatestTest;
        private Label lblTestDifficultyNote;
    }
}
