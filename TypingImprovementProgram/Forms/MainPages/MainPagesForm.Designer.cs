namespace TypingImprovementProgram.Forms
{
    partial class MainPagesForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnSidebarDashboard = new Button();
            btnSidebarPractice = new Button();
            btnSidebarStatistics = new Button();
            btnSidebarPrevTests = new Button();
            btnSidebarHelp = new Button();
            btnSidebarSettings = new Button();
            btnSidebarSignout = new Button();
            sqlCommandBuilder1 = new Microsoft.Data.SqlClient.SqlCommandBuilder();
            panelContent = new Panel();
            panelTop = new Panel();
            lblPageName = new Label();
            panelSidebar.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = SystemColors.ActiveCaptionText;
            panelSidebar.Controls.Add(flowLayoutPanel1);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Margin = new Padding(3, 2, 3, 2);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(192, 841);
            panelSidebar.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = Color.Azure;
            flowLayoutPanel1.Controls.Add(btnSidebarDashboard);
            flowLayoutPanel1.Controls.Add(btnSidebarPractice);
            flowLayoutPanel1.Controls.Add(btnSidebarStatistics);
            flowLayoutPanel1.Controls.Add(btnSidebarPrevTests);
            flowLayoutPanel1.Controls.Add(btnSidebarHelp);
            flowLayoutPanel1.Controls.Add(btnSidebarSettings);
            flowLayoutPanel1.Controls.Add(btnSidebarSignout);
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Margin = new Padding(3, 75, 3, 75);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(4, 105, 9, 8);
            flowLayoutPanel1.Size = new Size(192, 841);
            flowLayoutPanel1.TabIndex = 1;
            flowLayoutPanel1.WrapContents = false;
            // 
            // btnSidebarDashboard
            // 
            btnSidebarDashboard.FlatAppearance.BorderColor = Color.FromArgb(64, 64, 64);
            btnSidebarDashboard.FlatStyle = FlatStyle.Flat;
            btnSidebarDashboard.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarDashboard.Location = new Point(7, 107);
            btnSidebarDashboard.Margin = new Padding(3, 2, 3, 2);
            btnSidebarDashboard.Name = "btnSidebarDashboard";
            btnSidebarDashboard.Padding = new Padding(0, 4, 0, 4);
            btnSidebarDashboard.Size = new Size(184, 79);
            btnSidebarDashboard.TabIndex = 0;
            btnSidebarDashboard.Text = "Dashboard";
            btnSidebarDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarDashboard.UseVisualStyleBackColor = true;
            btnSidebarDashboard.Click += btnSidebarDashboard_Click;
            // 
            // btnSidebarPractice
            // 
            btnSidebarPractice.Dock = DockStyle.Top;
            btnSidebarPractice.FlatStyle = FlatStyle.Flat;
            btnSidebarPractice.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarPractice.Location = new Point(7, 190);
            btnSidebarPractice.Margin = new Padding(3, 2, 3, 2);
            btnSidebarPractice.Name = "btnSidebarPractice";
            btnSidebarPractice.Padding = new Padding(0, 4, 0, 4);
            btnSidebarPractice.Size = new Size(184, 79);
            btnSidebarPractice.TabIndex = 1;
            btnSidebarPractice.Text = "Practice";
            btnSidebarPractice.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarPractice.UseVisualStyleBackColor = true;
            btnSidebarPractice.Click += btnSidebarPractice_Click;
            // 
            // btnSidebarStatistics
            // 
            btnSidebarStatistics.Dock = DockStyle.Top;
            btnSidebarStatistics.FlatStyle = FlatStyle.Flat;
            btnSidebarStatistics.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarStatistics.Location = new Point(7, 273);
            btnSidebarStatistics.Margin = new Padding(3, 2, 3, 2);
            btnSidebarStatistics.Name = "btnSidebarStatistics";
            btnSidebarStatistics.Size = new Size(184, 79);
            btnSidebarStatistics.TabIndex = 2;
            btnSidebarStatistics.Text = "Statistics";
            btnSidebarStatistics.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarStatistics.UseVisualStyleBackColor = true;
            btnSidebarStatistics.Click += btnSidebarStatistics_Click;
            // 
            // btnSidebarPrevTests
            // 
            btnSidebarPrevTests.Dock = DockStyle.Top;
            btnSidebarPrevTests.FlatStyle = FlatStyle.Flat;
            btnSidebarPrevTests.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarPrevTests.Location = new Point(7, 356);
            btnSidebarPrevTests.Margin = new Padding(3, 2, 3, 2);
            btnSidebarPrevTests.Name = "btnSidebarPrevTests";
            btnSidebarPrevTests.Size = new Size(184, 79);
            btnSidebarPrevTests.TabIndex = 3;
            btnSidebarPrevTests.Text = "Previous\r\nTests";
            btnSidebarPrevTests.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarPrevTests.UseVisualStyleBackColor = true;
            btnSidebarPrevTests.Click += btnSidebarPrevTests_Click;
            // 
            // btnSidebarHelp
            // 
            btnSidebarHelp.Dock = DockStyle.Top;
            btnSidebarHelp.FlatStyle = FlatStyle.Flat;
            btnSidebarHelp.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarHelp.Location = new Point(7, 439);
            btnSidebarHelp.Margin = new Padding(3, 2, 3, 2);
            btnSidebarHelp.Name = "btnSidebarHelp";
            btnSidebarHelp.Size = new Size(184, 79);
            btnSidebarHelp.TabIndex = 4;
            btnSidebarHelp.Text = "Help ";
            btnSidebarHelp.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarHelp.UseVisualStyleBackColor = true;
            btnSidebarHelp.Click += btnSidebarHelp_Click;
            // 
            // btnSidebarSettings
            // 
            btnSidebarSettings.Dock = DockStyle.Top;
            btnSidebarSettings.FlatStyle = FlatStyle.Flat;
            btnSidebarSettings.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarSettings.Location = new Point(7, 522);
            btnSidebarSettings.Margin = new Padding(3, 2, 3, 2);
            btnSidebarSettings.Name = "btnSidebarSettings";
            btnSidebarSettings.Size = new Size(184, 79);
            btnSidebarSettings.TabIndex = 5;
            btnSidebarSettings.Text = "Settings";
            btnSidebarSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarSettings.UseVisualStyleBackColor = true;
            btnSidebarSettings.Click += btnSidebarSettings_Click;
            // 
            // btnSidebarSignout
            // 
            btnSidebarSignout.FlatStyle = FlatStyle.Flat;
            btnSidebarSignout.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            btnSidebarSignout.Location = new Point(7, 605);
            btnSidebarSignout.Margin = new Padding(3, 2, 3, 2);
            btnSidebarSignout.Name = "btnSidebarSignout";
            btnSidebarSignout.Padding = new Padding(0, 4, 0, 4);
            btnSidebarSignout.Size = new Size(184, 79);
            btnSidebarSignout.TabIndex = 6;
            btnSidebarSignout.Text = "Sign Out";
            btnSidebarSignout.TextAlign = ContentAlignment.MiddleLeft;
            btnSidebarSignout.UseVisualStyleBackColor = true;
            btnSidebarSignout.Click += btnSidebarSignout_Click;
            // 
            // panelContent
            // 
            panelContent.AutoSize = true;
            panelContent.BackColor = SystemColors.ControlDark;
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(192, 0);
            panelContent.Margin = new Padding(3, 2, 3, 2);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1325, 841);
            panelContent.TabIndex = 1;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.Azure;
            panelTop.Controls.Add(lblPageName);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(192, 0);
            panelTop.Margin = new Padding(3, 2, 3, 2);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1325, 75);
            panelTop.TabIndex = 1;
            // 
            // lblPageName
            // 
            lblPageName.AutoSize = true;
            lblPageName.BackColor = Color.Azure;
            lblPageName.Font = new Font("Segoe UI", 40.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageName.Location = new Point(5, 0);
            lblPageName.Name = "lblPageName";
            lblPageName.Size = new Size(304, 72);
            lblPageName.TabIndex = 0;
            lblPageName.Text = "Dashboard";
            // 
            // MainPagesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1517, 841);
            Controls.Add(panelTop);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            MinimumSize = new Size(1533, 880);
            Name = "MainPagesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainPages";
            FormClosing += MainPagesForm_FormClosing;
            panelSidebar.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelSidebar;
        private Button btnSidebarDashboard;
        private Microsoft.Data.SqlClient.SqlCommandBuilder sqlCommandBuilder1;
        private Button btnSidebarPractice;
        private Button btnSidebarStatistics;
        private Button btnSidebarSignout;
        private Button btnSidebarSettings;
        private Button btnSidebarHelp;
        private Button btnSidebarPrevTests;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panelContent;
        private Panel panelTop;
        private DashboardPage dashboardPage1;
        private Label lblPageName;
    }
}