namespace TypingImprovementProgram.Forms.MainPages
{
    partial class StatisticsPage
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            lblAverageWPM = new Label();
            lblBestWPM = new Label();
            lblAverageAccuracy = new Label();
            lblAverageWPMValue = new Label();
            lblBestWPMValue = new Label();
            lblAverageAccuracyValue = new Label();
            chartStatsVisualiser = new System.Windows.Forms.DataVisualization.Charting.Chart();
            btnChangeChart = new Button();
            label1 = new Label();
            lblCurrentProblemLetters = new Label();
            lblCurrentProblemBigrams = new Label();
            ((System.ComponentModel.ISupportInitialize)chartStatsVisualiser).BeginInit();
            SuspendLayout();
            // 
            // lblAverageWPM
            // 
            lblAverageWPM.AutoSize = true;
            lblAverageWPM.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageWPM.ImeMode = ImeMode.NoControl;
            lblAverageWPM.Location = new Point(13, 106);
            lblAverageWPM.Name = "lblAverageWPM";
            lblAverageWPM.Size = new Size(314, 55);
            lblAverageWPM.TabIndex = 9;
            lblAverageWPM.Text = "Average WPM:";
            lblAverageWPM.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBestWPM
            // 
            lblBestWPM.AutoSize = true;
            lblBestWPM.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBestWPM.ImeMode = ImeMode.NoControl;
            lblBestWPM.Location = new Point(632, 106);
            lblBestWPM.Name = "lblBestWPM";
            lblBestWPM.Size = new Size(238, 55);
            lblBestWPM.TabIndex = 10;
            lblBestWPM.Text = "Best WPM:";
            lblBestWPM.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAverageAccuracy
            // 
            lblAverageAccuracy.AutoSize = true;
            lblAverageAccuracy.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageAccuracy.ImeMode = ImeMode.NoControl;
            lblAverageAccuracy.Location = new Point(1111, 106);
            lblAverageAccuracy.Name = "lblAverageAccuracy";
            lblAverageAccuracy.Size = new Size(401, 55);
            lblAverageAccuracy.TabIndex = 11;
            lblAverageAccuracy.Text = "Average Accuracy:";
            lblAverageAccuracy.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAverageWPMValue
            // 
            lblAverageWPMValue.AutoSize = true;
            lblAverageWPMValue.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageWPMValue.ImeMode = ImeMode.NoControl;
            lblAverageWPMValue.Location = new Point(102, 161);
            lblAverageWPMValue.Name = "lblAverageWPMValue";
            lblAverageWPMValue.Size = new Size(50, 55);
            lblAverageWPMValue.TabIndex = 12;
            lblAverageWPMValue.Text = "0";
            lblAverageWPMValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBestWPMValue
            // 
            lblBestWPMValue.AutoSize = true;
            lblBestWPMValue.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBestWPMValue.ImeMode = ImeMode.NoControl;
            lblBestWPMValue.Location = new Point(686, 161);
            lblBestWPMValue.Name = "lblBestWPMValue";
            lblBestWPMValue.Size = new Size(50, 55);
            lblBestWPMValue.TabIndex = 13;
            lblBestWPMValue.Text = "0";
            lblBestWPMValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAverageAccuracyValue
            // 
            lblAverageAccuracyValue.AutoSize = true;
            lblAverageAccuracyValue.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAverageAccuracyValue.ImeMode = ImeMode.NoControl;
            lblAverageAccuracyValue.Location = new Point(1228, 161);
            lblAverageAccuracyValue.Name = "lblAverageAccuracyValue";
            lblAverageAccuracyValue.Size = new Size(50, 55);
            lblAverageAccuracyValue.TabIndex = 14;
            lblAverageAccuracyValue.Text = "0";
            lblAverageAccuracyValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // chartStatsVisualiser
            // 
            chartStatsVisualiser.BackColor = SystemColors.ControlDark;
            chartStatsVisualiser.BorderlineColor = SystemColors.ControlDark;
            chartStatsVisualiser.BorderlineWidth = 0;
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.IsStartedFromZero = false;
            chartArea1.AxisX.LabelStyle.Font = new Font("Microsoft Sans Serif", 16F);
            chartArea1.AxisX.LabelStyle.Format = "dd/MM";
            chartArea1.AxisX.Title = "Test Date";
            chartArea1.AxisX.TitleFont = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            chartArea1.AxisY.IsLabelAutoFit = false;
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.AxisY.LabelStyle.Font = new Font("Microsoft Sans Serif", 16F);
            chartArea1.AxisY.Title = "Net Words Per Minute (WPM)";
            chartArea1.AxisY.TitleFont = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            chartArea1.Name = "ChartArea1";
            chartStatsVisualiser.ChartAreas.Add(chartArea1);
            chartStatsVisualiser.Location = new Point(3, 228);
            chartStatsVisualiser.Name = "chartStatsVisualiser";
            series1.BorderWidth = 6;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.IsXValueIndexed = true;
            series1.MarkerColor = Color.Black;
            series1.MarkerSize = 7;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series1.Name = "Net WPM";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            chartStatsVisualiser.Series.Add(series1);
            chartStatsVisualiser.Size = new Size(1496, 698);
            chartStatsVisualiser.TabIndex = 15;
            chartStatsVisualiser.TabStop = false;
            chartStatsVisualiser.Text = "chart1";
            // 
            // btnChangeChart
            // 
            btnChangeChart.BackColor = SystemColors.ControlLightLight;
            btnChangeChart.Font = new Font("Trebuchet MS", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChangeChart.Location = new Point(1211, 872);
            btnChangeChart.Name = "btnChangeChart";
            btnChangeChart.Size = new Size(288, 65);
            btnChangeChart.TabIndex = 16;
            btnChangeChart.Text = "Change Chart";
            btnChangeChart.UseVisualStyleBackColor = false;
            btnChangeChart.Click += btnChangeChart_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ImeMode = ImeMode.NoControl;
            label1.Location = new Point(4, 936);
            label1.Name = "label1";
            label1.Size = new Size(368, 165);
            label1.TabIndex = 17;
            label1.Text = "Current Problem\r\nLetters and \r\nBigrams:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCurrentProblemLetters
            // 
            lblCurrentProblemLetters.AutoSize = true;
            lblCurrentProblemLetters.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentProblemLetters.ImeMode = ImeMode.NoControl;
            lblCurrentProblemLetters.Location = new Point(403, 936);
            lblCurrentProblemLetters.Name = "lblCurrentProblemLetters";
            lblCurrentProblemLetters.Size = new Size(50, 55);
            lblCurrentProblemLetters.TabIndex = 18;
            lblCurrentProblemLetters.Text = "0";
            lblCurrentProblemLetters.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCurrentProblemBigrams
            // 
            lblCurrentProblemBigrams.AutoSize = true;
            lblCurrentProblemBigrams.Font = new Font("Trebuchet MS", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentProblemBigrams.ImeMode = ImeMode.NoControl;
            lblCurrentProblemBigrams.Location = new Point(403, 1029);
            lblCurrentProblemBigrams.Name = "lblCurrentProblemBigrams";
            lblCurrentProblemBigrams.Size = new Size(50, 55);
            lblCurrentProblemBigrams.TabIndex = 19;
            lblCurrentProblemBigrams.Text = "0";
            lblCurrentProblemBigrams.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // StatisticsPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblCurrentProblemBigrams);
            Controls.Add(lblCurrentProblemLetters);
            Controls.Add(label1);
            Controls.Add(btnChangeChart);
            Controls.Add(chartStatsVisualiser);
            Controls.Add(lblAverageAccuracyValue);
            Controls.Add(lblBestWPMValue);
            Controls.Add(lblAverageWPMValue);
            Controls.Add(lblAverageAccuracy);
            Controls.Add(lblBestWPM);
            Controls.Add(lblAverageWPM);
            Name = "StatisticsPage";
            Size = new Size(1512, 1113);
            ((System.ComponentModel.ISupportInitialize)chartStatsVisualiser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAverageWPM;
        private Label lblBestWPM;
        private Label lblAverageAccuracy;
        private Label lblAverageWPMValue;
        private Label lblBestWPMValue;
        private Label lblAverageAccuracyValue;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatsVisualiser;
        private Button btnChangeChart;
        private Label label1;
        private Label lblCurrentProblemLetters;
        private Label lblCurrentProblemBigrams;
    }
}
