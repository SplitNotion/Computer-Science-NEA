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
            label1 = new Label();
            lblAverageWPM = new Label();
            label2 = new Label();
            lblAverageAccuracy = new Label();
            label3 = new Label();
            lblBestWPM = new Label();
            label4 = new Label();
            lblTestsCompleted = new Label();
            label5 = new Label();
            lblTestDate = new Label();
            lblLatestWPM = new Label();
            lblLatestAccuracy = new Label();
            lblLatestDifficulty = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label1.ForeColor = Color.DarkSlateGray;
            label1.Location = new Point(59, 289);
            label1.Name = "label1";
            label1.Size = new Size(271, 50);
            label1.TabIndex = 16;
            label1.Text = "Average WPM:";
            // 
            // lblAverageWPM
            // 
            lblAverageWPM.AutoSize = true;
            lblAverageWPM.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblAverageWPM.Location = new Point(133, 339);
            lblAverageWPM.Name = "lblAverageWPM";
            lblAverageWPM.Size = new Size(43, 50);
            lblAverageWPM.TabIndex = 17;
            lblAverageWPM.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label2.ForeColor = Color.DarkSlateGray;
            label2.Location = new Point(580, 289);
            label2.Name = "label2";
            label2.Size = new Size(329, 50);
            label2.TabIndex = 18;
            label2.Text = "Average Accuracy:";
            // 
            // lblAverageAccuracy
            // 
            lblAverageAccuracy.AutoSize = true;
            lblAverageAccuracy.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblAverageAccuracy.Location = new Point(678, 339);
            lblAverageAccuracy.Name = "lblAverageAccuracy";
            lblAverageAccuracy.Size = new Size(43, 50);
            lblAverageAccuracy.TabIndex = 19;
            lblAverageAccuracy.Text = "0";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label3.ForeColor = Color.DarkSlateGray;
            label3.Location = new Point(80, 612);
            label3.Name = "label3";
            label3.Size = new Size(204, 50);
            label3.TabIndex = 20;
            label3.Text = "Best WPM:";
            // 
            // lblBestWPM
            // 
            lblBestWPM.AutoSize = true;
            lblBestWPM.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblBestWPM.Location = new Point(132, 662);
            lblBestWPM.Name = "lblBestWPM";
            lblBestWPM.Size = new Size(43, 50);
            lblBestWPM.TabIndex = 21;
            lblBestWPM.Text = "0";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label4.ForeColor = Color.DarkSlateGray;
            label4.Location = new Point(1129, 289);
            label4.Name = "label4";
            label4.Size = new Size(307, 50);
            label4.TabIndex = 22;
            label4.Text = "Tests Completed:";
            // 
            // lblTestsCompleted
            // 
            lblTestsCompleted.AutoSize = true;
            lblTestsCompleted.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTestsCompleted.Location = new Point(1246, 339);
            lblTestsCompleted.Name = "lblTestsCompleted";
            lblTestsCompleted.Size = new Size(43, 50);
            lblTestsCompleted.TabIndex = 23;
            lblTestsCompleted.Text = "0";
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
            lblLatestWPM.Location = new Point(651, 976);
            lblLatestWPM.Name = "lblLatestWPM";
            lblLatestWPM.Size = new Size(43, 50);
            lblLatestWPM.TabIndex = 26;
            lblLatestWPM.Text = "0";
            // 
            // lblLatestAccuracy
            // 
            lblLatestAccuracy.AutoSize = true;
            lblLatestAccuracy.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblLatestAccuracy.Location = new Point(1175, 983);
            lblLatestAccuracy.Name = "lblLatestAccuracy";
            lblLatestAccuracy.Size = new Size(43, 50);
            lblLatestAccuracy.TabIndex = 27;
            lblLatestAccuracy.Text = "0";
            // 
            // lblLatestDifficulty
            // 
            lblLatestDifficulty.AutoSize = true;
            lblLatestDifficulty.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblLatestDifficulty.Location = new Point(58, 976);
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
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label7.ForeColor = Color.DarkSlateGray;
            label7.Location = new Point(615, 612);
            label7.Name = "label7";
            label7.Size = new Size(262, 50);
            label7.TabIndex = 30;
            label7.Text = "Best Accuracy:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label8.ForeColor = Color.DarkSlateGray;
            label8.Location = new Point(1117, 612);
            label8.Name = "label8";
            label8.Size = new Size(341, 50);
            label8.TabIndex = 31;
            label8.Text = "Total Words Typed:";
            // 
            // lblBestAccuracy
            // 
            lblBestAccuracy.AutoSize = true;
            lblBestAccuracy.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblBestAccuracy.Location = new Point(702, 662);
            lblBestAccuracy.Name = "lblBestAccuracy";
            lblBestAccuracy.Size = new Size(43, 50);
            lblBestAccuracy.TabIndex = 32;
            lblBestAccuracy.Text = "0";
            // 
            // lblTotalWordsTyped
            // 
            lblTotalWordsTyped.AutoSize = true;
            lblTotalWordsTyped.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTotalWordsTyped.Location = new Point(1235, 662);
            lblTotalWordsTyped.Name = "lblTotalWordsTyped";
            lblTotalWordsTyped.Size = new Size(43, 50);
            lblTotalWordsTyped.TabIndex = 33;
            lblTotalWordsTyped.Text = "0";
            // 
            // DashboardPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            Controls.Add(lblTotalWordsTyped);
            Controls.Add(lblBestAccuracy);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(lblLatestDifficulty);
            Controls.Add(lblLatestAccuracy);
            Controls.Add(lblLatestWPM);
            Controls.Add(lblTestDate);
            Controls.Add(label5);
            Controls.Add(lblTestsCompleted);
            Controls.Add(label4);
            Controls.Add(lblBestWPM);
            Controls.Add(label3);
            Controls.Add(lblAverageAccuracy);
            Controls.Add(label2);
            Controls.Add(lblAverageWPM);
            Controls.Add(label1);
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
        private Label label1;
        private Label lblAverageWPM;
        private Label label2;
        private Label lblAverageAccuracy;
        private Label label3;
        private Label lblBestWPM;
        private Label label4;
        private Label lblTestsCompleted;
        private Label label5;
        private Label lblTestDate;
        private Label lblLatestWPM;
        private Label lblLatestAccuracy;
        private Label lblLatestDifficulty;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblBestAccuracy;
        private Label lblTotalWordsTyped;
    }
}
