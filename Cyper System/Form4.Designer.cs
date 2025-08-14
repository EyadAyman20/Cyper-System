namespace Cyper_System
{
    partial class Form4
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
            button1 = new Button();
            Start_Time = new Button();
            End_Time = new Button();
            Show_Tottal = new Button();
            label1 = new Label();
            label2 = new Label();
            button2 = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(62, 59);
            button1.TabIndex = 0;
            button1.Text = "back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Start_Time
            // 
            Start_Time.Location = new Point(341, 114);
            Start_Time.Name = "Start_Time";
            Start_Time.Size = new Size(123, 36);
            Start_Time.TabIndex = 1;
            Start_Time.Text = "Start Time";
            Start_Time.UseVisualStyleBackColor = true;
            Start_Time.Click += Start_Time_Click;
            // 
            // End_Time
            // 
            End_Time.Location = new Point(341, 189);
            End_Time.Name = "End_Time";
            End_Time.Size = new Size(123, 36);
            End_Time.TabIndex = 2;
            End_Time.Text = "End Time";
            End_Time.UseVisualStyleBackColor = true;
            End_Time.Click += End_Time_Click;
            // 
            // Show_Tottal
            // 
            Show_Tottal.Location = new Point(341, 298);
            Show_Tottal.Name = "Show_Tottal";
            Show_Tottal.Size = new Size(123, 36);
            Show_Tottal.TabIndex = 3;
            Show_Tottal.Text = "Show Total Profit";
            Show_Tottal.UseVisualStyleBackColor = true;
            Show_Tottal.Click += Show_Tottal_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(380, 32);
            label1.Name = "label1";
            label1.Size = new Size(13, 15);
            label1.TabIndex = 4;
            label1.Text = "1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(595, 34);
            label2.Name = "label2";
            label2.Size = new Size(38, 15);
            label2.TabIndex = 5;
            label2.Text = "label2";
            label2.Click += label2_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Location = new Point(701, 382);
            button2.Name = "button2";
            button2.Size = new Size(74, 56);
            button2.TabIndex = 6;
            button2.Text = "Delete Device";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(181, 12);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 8;
            label3.Text = "time";
            label3.Click += label3_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Show_Tottal);
            Controls.Add(End_Time);
            Controls.Add(Start_Time);
            Controls.Add(button1);
            Name = "Form4";
            Text = "Form4";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button Start_Time;
        private Button End_Time;
        private Button Show_Tottal;
        private Label label1;
        private Label label2;
        private Button button2;
        private Label label3;
    }
}