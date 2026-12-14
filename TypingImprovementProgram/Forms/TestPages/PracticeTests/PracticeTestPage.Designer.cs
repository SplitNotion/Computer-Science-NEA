namespace TypingImprovementProgram.Forms.SetupPages
{
    partial class PracticeTestPage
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
            components = new System.ComponentModel.Container();
            lblPracticeTestPage = new Label();
            btnContinuePracticeTest = new Button();
            keyboardPanel = new Panel();
            keyboardVisualiserControl1 = new KeyboardVisualiserControl();
            lbltypedWordProgressCounter = new Label();
            lblCapsLockOnWarning = new Label();
            testTimer = new System.Windows.Forms.Timer(components);
            lblTimerDisplay = new Label();
            lblRawWPMResult = new Label();
            label1 = new Label();
            keyboardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblPracticeTestPage
            // 
            lblPracticeTestPage.AutoSize = true;
            lblPracticeTestPage.Font = new Font("Trebuchet MS", 42F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPracticeTestPage.Location = new Point(3, 0);
            lblPracticeTestPage.Name = "lblPracticeTestPage";
            lblPracticeTestPage.Size = new Size(536, 89);
            lblPracticeTestPage.TabIndex = 0;
            lblPracticeTestPage.Text = "PRACTICE TEST";
            // 
            // btnContinuePracticeTest
            // 
            btnContinuePracticeTest.Font = new Font("Trebuchet MS", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnContinuePracticeTest.Location = new Point(1401, 18);
            btnContinuePracticeTest.Name = "btnContinuePracticeTest";
            btnContinuePracticeTest.Size = new Size(318, 117);
            btnContinuePracticeTest.TabIndex = 1;
            btnContinuePracticeTest.Text = "Continue ➔";
            btnContinuePracticeTest.UseVisualStyleBackColor = true;
            btnContinuePracticeTest.Click += btnContinuePracticeTest_Click;
            // 
            // keyboardPanel
            // 
            keyboardPanel.BackColor = Color.CadetBlue;
            keyboardPanel.Controls.Add(keyboardVisualiserControl1);
            keyboardPanel.Location = new Point(247, 654);
            keyboardPanel.Name = "keyboardPanel";
            keyboardPanel.Size = new Size(1220, 400);
            keyboardPanel.TabIndex = 2;
            // 
            // keyboardVisualiserControl1
            // 
            keyboardVisualiserControl1.Dock = DockStyle.Fill;
            keyboardVisualiserControl1.Font = new Font("Arial", 24F);
            keyboardVisualiserControl1.Location = new Point(0, 0);
            keyboardVisualiserControl1.Name = "keyboardVisualiserControl1";
            keyboardVisualiserControl1.Size = new Size(1220, 400);
            keyboardVisualiserControl1.TabIndex = 0;
            keyboardVisualiserControl1.TabStop = false;
            // 
            // lbltypedWordProgressCounter
            // 
            lbltypedWordProgressCounter.AutoSize = true;
            lbltypedWordProgressCounter.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbltypedWordProgressCounter.Location = new Point(41, 254);
            lbltypedWordProgressCounter.Name = "lbltypedWordProgressCounter";
            lbltypedWordProgressCounter.Size = new Size(95, 62);
            lbltypedWordProgressCounter.TabIndex = 3;
            lbltypedWordProgressCounter.Text = "0/0";
            // 
            // lblCapsLockOnWarning
            // 
            lblCapsLockOnWarning.AutoSize = true;
            lblCapsLockOnWarning.BackColor = SystemColors.ControlDarkDark;
            lblCapsLockOnWarning.BorderStyle = BorderStyle.FixedSingle;
            lblCapsLockOnWarning.Font = new Font("Segoe UI", 28.2F);
            lblCapsLockOnWarning.ForeColor = Color.Salmon;
            lblCapsLockOnWarning.Location = new Point(173, 252);
            lblCapsLockOnWarning.Name = "lblCapsLockOnWarning";
            lblCapsLockOnWarning.Size = new Size(410, 64);
            lblCapsLockOnWarning.TabIndex = 5;
            lblCapsLockOnWarning.Text = "CAPS LOCK IS ON!";
            // 
            // testTimer
            // 
            testTimer.Interval = 1000;
            testTimer.Tick += testTimer_Tick;
            // 
            // lblTimerDisplay
            // 
            lblTimerDisplay.AutoSize = true;
            lblTimerDisplay.Font = new Font("Segoe UI", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTimerDisplay.Location = new Point(41, 235);
            lblTimerDisplay.Name = "lblTimerDisplay";
            lblTimerDisplay.Size = new Size(105, 81);
            lblTimerDisplay.TabIndex = 6;
            lblTimerDisplay.Text = "30";
            lblTimerDisplay.Visible = false;
            // 
            // lblRawWPMResult
            // 
            lblRawWPMResult.AutoSize = true;
            lblRawWPMResult.Font = new Font("Trebuchet MS", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRawWPMResult.Location = new Point(26, 252);
            lblRawWPMResult.Name = "lblRawWPMResult";
            lblRawWPMResult.Size = new Size(249, 100);
            lblRawWPMResult.TabIndex = 7;
            lblRawWPMResult.Text = "WPM:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(72, 426);
            label1.Name = "label1";
            label1.Size = new Size(133, 59);
            label1.TabIndex = 8;
            label1.Text = "Raw:";
            // 
            // PracticeTestPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(label1);
            Controls.Add(lblRawWPMResult);
            Controls.Add(lblTimerDisplay);
            Controls.Add(lblCapsLockOnWarning);
            Controls.Add(lbltypedWordProgressCounter);
            Controls.Add(keyboardPanel);
            Controls.Add(btnContinuePracticeTest);
            Controls.Add(lblPracticeTestPage);
            Name = "PracticeTestPage";
            Size = new Size(1736, 1106);
            KeyUp += CapsLockChecker;
            keyboardPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPracticeTestPage;
        private Button btnContinuePracticeTest;
        private Panel keyboardPanel;
        private KeyboardVisualiserControl keyboardVisualiserControl1;
        private Label lbltypedWordProgressCounter;
        private Label lblCapsLockOnWarning;
        private System.Windows.Forms.Timer testTimer;
        private Label lblTimerDisplay;
        private Label lblRawWPMResult;
        private Label label1;
    }
}
