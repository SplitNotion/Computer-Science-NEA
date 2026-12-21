namespace TypingImprovementProgram.Forms
{
    partial class DashboardPage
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
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            lblWelcomeUser = new Label();
            lblTestDifficultyNote = new Label();
            lblAverageWPM = new Label();
            lblAverageAccuracy = new Label();
            lblBestWPM = new Label();
            lblTestsCompleted = new Label();
            label5 = new Label();
            lblTestDate = new Label();
            lblLatestWPM = new Label();
            lblLatestAccuracy = new Label();
            lblLatestDifficulty = new Label();
            label6 = new Label();
            lblBestAccuracy = new Label();
            lblTotalWordsTyped = new Label();
            SuspendLayout();
            // 
            // lblWelcomeUser
            // 
            lblWelcomeUser.AutoSize = true;
            lblWelcomeUser.BackColor = SystemColors.ControlDark;
            lblWelcomeUser.Font = new Font("Trebuchet MS", 40.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcomeUser.ForeColor = Color.White;
            lblWelcomeUser.Location = new Point(3, 109);
            lblWelcomeUser.Name = "lblWelcomeUser";
            lblWelcomeUser.Size = new Size(606, 84);
            lblWelcomeUser.TabIndex = 1;
            lblWelcomeUser.Text = "Welcome, <user>!";
            // 
            // lblTestDifficultyNote
            // 
            lblTestDifficultyNote.AutoSize = true;
            lblTestDifficultyNote.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold | FontStyle.Underline);
            lblTestDifficultyNote.ForeColor = Color.Navy;
            lblTestDifficultyNote.Location = new Point(12, 224);
            lblTestDifficultyNote.Name = "lblTestDifficultyNote";
            lblTestDifficultyNote.Size = new Size(618, 50);
            lblTestDifficultyNote.TabIndex = 15;
            lblTestDifficultyNote.Text = "Here's a summary of your progress:";
            // 
            // lblAverageWPM
            // 
            lblAverageWPM.AutoSize = true;
            lblAverageWPM.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblAverageWPM.ForeColor = Color.DarkSlateGray;
            lblAverageWPM.Location = new Point(59, 289);
            lblAverageWPM.Name = "lblAverageWPM";
            lblAverageWPM.Size = new Size(271, 50);
            lblAverageWPM.TabIndex = 16;
            lblAverageWPM.Text = "Average WPM:";
            lblAverageWPM.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAverageAccuracy
            // 
            lblAverageAccuracy.AutoSize = true;
            lblAverageAccuracy.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblAverageAccuracy.ForeColor = Color.DarkSlateGray;
            lblAverageAccuracy.Location = new Point(580, 289);
            lblAverageAccuracy.Name = "lblAverageAccuracy";
            lblAverageAccuracy.Size = new Size(329, 50);
            lblAverageAccuracy.TabIndex = 18;
            lblAverageAccuracy.Text = "Average Accuracy:";
            lblAverageAccuracy.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBestWPM
            // 
            lblBestWPM.AutoSize = true;
            lblBestWPM.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblBestWPM.ForeColor = Color.DarkSlateGray;
            lblBestWPM.Location = new Point(80, 612);
            lblBestWPM.Name = "lblBestWPM";
            lblBestWPM.Size = new Size(204, 50);
            lblBestWPM.TabIndex = 20;
            lblBestWPM.Text = "Best WPM:";
            lblBestWPM.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTestsCompleted
            // 
            lblTestsCompleted.AutoSize = true;
            lblTestsCompleted.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTestsCompleted.ForeColor = Color.DarkSlateGray;
            lblTestsCompleted.Location = new Point(1129, 289);
            lblTestsCompleted.Name = "lblTestsCompleted";
            lblTestsCompleted.Size = new Size(307, 50);
            lblTestsCompleted.TabIndex = 22;
            lblTestsCompleted.Text = "Tests Completed:";
            lblTestsCompleted.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(12, 848);
            label5.Name = "label5";
            label5.Size = new Size(361, 50);
            label5.TabIndex = 24;
            label5.Text = "Latest Test Statistics:";
            // 
            // lblTestDate
            // 
            lblTestDate.AutoSize = true;
            lblTestDate.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTestDate.Location = new Point(21, 911);
            lblTestDate.Name = "lblTestDate";
            lblTestDate.Size = new Size(43, 50);
            lblTestDate.TabIndex = 25;
            lblTestDate.Text = "0";
            // 
            // lblLatestWPM
            // 
            lblLatestWPM.AutoSize = true;
            lblLatestWPM.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblLatestWPM.Location = new Point(677, 976);
            lblLatestWPM.Name = "lblLatestWPM";
            lblLatestWPM.Size = new Size(43, 50);
            lblLatestWPM.TabIndex = 26;
            lblLatestWPM.Text = "0";
            // 
            // lblLatestAccuracy
            // 
            lblLatestAccuracy.AutoSize = true;
            lblLatestAccuracy.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblLatestAccuracy.Location = new Point(1180, 976);
            lblLatestAccuracy.Name = "lblLatestAccuracy";
            lblLatestAccuracy.Size = new Size(43, 50);
            lblLatestAccuracy.TabIndex = 27;
            lblLatestAccuracy.Text = "0";
            // 
            // lblLatestDifficulty
            // 
            lblLatestDifficulty.AutoSize = true;
            lblLatestDifficulty.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblLatestDifficulty.Location = new Point(59, 976);
            lblLatestDifficulty.Name = "lblLatestDifficulty";
            lblLatestDifficulty.Size = new Size(43, 50);
            lblLatestDifficulty.TabIndex = 28;
            lblLatestDifficulty.Text = "0";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 22.2F, FontStyle.Bold | FontStyle.Underline);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(12, 540);
            label6.Name = "label6";
            label6.Size = new Size(318, 50);
            label6.TabIndex = 29;
            label6.Text = "Personal Records:";
            // 
            // lblBestAccuracy
            // 
            lblBestAccuracy.AutoSize = true;
            lblBestAccuracy.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblBestAccuracy.ForeColor = Color.DarkSlateGray;
            lblBestAccuracy.Location = new Point(615, 612);
            lblBestAccuracy.Name = "lblBestAccuracy";
            lblBestAccuracy.Size = new Size(262, 50);
            lblBestAccuracy.TabIndex = 30;
            lblBestAccuracy.Text = "Best Accuracy:";
            lblBestAccuracy.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalWordsTyped
            // 
            lblTotalWordsTyped.AutoSize = true;
            lblTotalWordsTyped.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTotalWordsTyped.ForeColor = Color.DarkSlateGray;
            lblTotalWordsTyped.Location = new Point(1117, 612);
            lblTotalWordsTyped.Name = "lblTotalWordsTyped";
            lblTotalWordsTyped.Size = new Size(341, 50);
            lblTotalWordsTyped.TabIndex = 31;
            lblTotalWordsTyped.Text = "Total Words Typed:";
            lblTotalWordsTyped.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            Controls.Add(lblTotalWordsTyped);
            Controls.Add(lblBestAccuracy);
            Controls.Add(label6);
            Controls.Add(lblLatestDifficulty);
            Controls.Add(lblLatestAccuracy);
            Controls.Add(lblLatestWPM);
            Controls.Add(lblTestDate);
            Controls.Add(label5);
            Controls.Add(lblTestsCompleted);
            Controls.Add(lblBestWPM);
            Controls.Add(lblAverageAccuracy);
            Controls.Add(lblAverageWPM);
            Controls.Add(lblTestDifficultyNote);
            Controls.Add(lblWelcomeUser);
            Name = "DashboardPage";
            Size = new Size(1512, 1113);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Label lblWelcomeUser;
        private Label lblTestDifficultyNote;
        private Label lblAverageWPM;
        private Label lblAverageAccuracy;
        private Label lblBestWPM;
        private Label lblTestsCompleted;
        private Label label5;
        private Label lblTestDate;
        private Label lblLatestWPM;
        private Label lblLatestAccuracy;
        private Label lblLatestDifficulty;
        private Label label6;
        private Label lblBestAccuracy;
        private Label lblTotalWordsTyped;
    }
}
