namespace TypingImprovementProgram.Forms.MainPages
{
    partial class HelpPage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HelpPage));
            lbl1 = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // lbl1
            // 
            lbl1.AutoSize = true;
            lbl1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl1.Location = new Point(0, 215);
            lbl1.Name = "lbl1";
            lbl1.Size = new Size(1291, 50);
            lbl1.TabIndex = 15;
            lbl1.Text = resources.GetString("lbl1.Text");
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(3, 327);
            label1.Name = "label1";
            label1.Size = new Size(1296, 250);
            label1.TabIndex = 16;
            label1.Text = resources.GetString("label1.Text");
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 185);
            label2.Name = "label2";
            label2.Size = new Size(305, 30);
            label2.TabIndex = 17;
            label2.Text = "How does the program work?";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Underline);
            label3.Location = new Point(3, 297);
            label3.Name = "label3";
            label3.Size = new Size(441, 30);
            label3.TabIndex = 18;
            label3.Text = "What do values mean in the statistics page?";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Underline);
            label4.Location = new Point(6, 598);
            label4.Name = "label4";
            label4.Size = new Size(632, 30);
            label4.TabIndex = 20;
            label4.Text = "Why am I able to delete Previous Tests on the Statistics Screen?";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(6, 628);
            label5.Name = "label5";
            label5.Size = new Size(1268, 50);
            label5.TabIndex = 19;
            label5.Text = resources.GetString("label5.Text");
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label6.Location = new Point(3, 79);
            label6.Name = "label6";
            label6.Size = new Size(181, 30);
            label6.TabIndex = 22;
            label6.Text = "Where do I start?";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 109);
            label7.Name = "label7";
            label7.Size = new Size(1278, 50);
            label7.TabIndex = 21;
            label7.Text = resources.GetString("label7.Text");
            // 
            // HelpPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label6);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lbl1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "HelpPage";
            Size = new Size(1323, 835);
            Load += HelpPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}
