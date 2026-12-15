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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PracticeTestPage));
            lblPracticeTestPage = new Label();
            btnContinuePracticeTest = new Button();
            keyboardPanel = new Panel();
            keyboardVisualiserControl1 = new KeyboardVisualiserControl();
            lbltypedWordProgressCounter = new Label();
            lblCapsLockOnWarning = new Label();
            testTimer = new System.Windows.Forms.Timer(components);
            lblTimerDisplay = new Label();
            lblWPMResult = new Label();
            lblrawWPMResult = new Label();
            lblAccuracyResult = new Label();
            lblTotalMistakesResult = new Label();
            lblTestDurationResult = new Label();
            lblTestOptions = new Label();
            keyboardPanel.SuspendLayout();
            SuspendLayout();
            // 
            // lblPracticeTestPage
            // 
            resources.ApplyResources(lblPracticeTestPage, "lblPracticeTestPage");
            lblPracticeTestPage.Name = "lblPracticeTestPage";
            // 
            // btnContinuePracticeTest
            // 
            resources.ApplyResources(btnContinuePracticeTest, "btnContinuePracticeTest");
            btnContinuePracticeTest.Name = "btnContinuePracticeTest";
            btnContinuePracticeTest.UseVisualStyleBackColor = true;
            btnContinuePracticeTest.Click += btnContinuePracticeTest_Click;
            // 
            // keyboardPanel
            // 
            keyboardPanel.BackColor = Color.CadetBlue;
            keyboardPanel.Controls.Add(keyboardVisualiserControl1);
            resources.ApplyResources(keyboardPanel, "keyboardPanel");
            keyboardPanel.Name = "keyboardPanel";
            // 
            // keyboardVisualiserControl1
            // 
            resources.ApplyResources(keyboardVisualiserControl1, "keyboardVisualiserControl1");
            keyboardVisualiserControl1.Name = "keyboardVisualiserControl1";
            keyboardVisualiserControl1.TabStop = false;
            // 
            // lbltypedWordProgressCounter
            // 
            resources.ApplyResources(lbltypedWordProgressCounter, "lbltypedWordProgressCounter");
            lbltypedWordProgressCounter.Name = "lbltypedWordProgressCounter";
            // 
            // lblCapsLockOnWarning
            // 
            resources.ApplyResources(lblCapsLockOnWarning, "lblCapsLockOnWarning");
            lblCapsLockOnWarning.BackColor = SystemColors.ControlDarkDark;
            lblCapsLockOnWarning.BorderStyle = BorderStyle.FixedSingle;
            lblCapsLockOnWarning.ForeColor = Color.Salmon;
            lblCapsLockOnWarning.Name = "lblCapsLockOnWarning";
            // 
            // testTimer
            // 
            testTimer.Interval = 1000;
            testTimer.Tick += testTimer_Tick;
            // 
            // lblTimerDisplay
            // 
            resources.ApplyResources(lblTimerDisplay, "lblTimerDisplay");
            lblTimerDisplay.Name = "lblTimerDisplay";
            // 
            // lblWPMResult
            // 
            resources.ApplyResources(lblWPMResult, "lblWPMResult");
            lblWPMResult.Name = "lblWPMResult";
            // 
            // lblrawWPMResult
            // 
            resources.ApplyResources(lblrawWPMResult, "lblrawWPMResult");
            lblrawWPMResult.Name = "lblrawWPMResult";
            // 
            // lblAccuracyResult
            // 
            resources.ApplyResources(lblAccuracyResult, "lblAccuracyResult");
            lblAccuracyResult.Name = "lblAccuracyResult";
            // 
            // lblTotalMistakesResult
            // 
            resources.ApplyResources(lblTotalMistakesResult, "lblTotalMistakesResult");
            lblTotalMistakesResult.Name = "lblTotalMistakesResult";
            // 
            // lblTestDurationResult
            // 
            resources.ApplyResources(lblTestDurationResult, "lblTestDurationResult");
            lblTestDurationResult.Name = "lblTestDurationResult";
            // 
            // lblTestOptions
            // 
            resources.ApplyResources(lblTestOptions, "lblTestOptions");
            lblTestOptions.BackColor = SystemColors.ControlDarkDark;
            lblTestOptions.ForeColor = SystemColors.ControlLight;
            lblTestOptions.Name = "lblTestOptions";
            // 
            // PracticeTestPage
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(lblTestOptions);
            Controls.Add(lblTestDurationResult);
            Controls.Add(lblTotalMistakesResult);
            Controls.Add(lblAccuracyResult);
            Controls.Add(lblrawWPMResult);
            Controls.Add(lblWPMResult);
            Controls.Add(lblTimerDisplay);
            Controls.Add(lblCapsLockOnWarning);
            Controls.Add(lbltypedWordProgressCounter);
            Controls.Add(keyboardPanel);
            Controls.Add(btnContinuePracticeTest);
            Controls.Add(lblPracticeTestPage);
            Name = "PracticeTestPage";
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
        private Label lblWPMResult;
        private Label lblrawWPMResult;
        private Label lblAccuracyResult;
        private Label lblTotalMistakesResult;
        private Label lblTestDurationResult;
        private Label lblTestOptions;
    }
}
