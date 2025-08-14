namespace Cyper_System
{
    partial class Form2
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
            BackButton = new Button();
            DeviceNameTxtBox = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            isps5 = new RadioButton();
            isps4 = new RadioButton();
            AddDeviceButton = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // BackButton
            // 
            BackButton.Location = new Point(22, 15);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(62, 57);
            BackButton.TabIndex = 0;
            BackButton.Text = "back";
            BackButton.UseVisualStyleBackColor = true;
            BackButton.Click += button1_Click;
            // 
            // DeviceNameTxtBox
            // 
            DeviceNameTxtBox.Location = new Point(530, 125);
            DeviceNameTxtBox.Multiline = true;
            DeviceNameTxtBox.Name = "DeviceNameTxtBox";
            DeviceNameTxtBox.Size = new Size(100, 23);
            DeviceNameTxtBox.TabIndex = 1;
            DeviceNameTxtBox.TextChanged += DeviceNameTxtBox_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(555, 107);
            label1.Name = "label1";
            label1.Size = new Size(75, 15);
            label1.TabIndex = 2;
            label1.Text = "Device name";
            label1.Click += label1_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(isps5);
            groupBox1.Controls.Add(isps4);
            groupBox1.Location = new Point(680, 103);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(108, 79);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Device Type";
            // 
            // isps5
            // 
            isps5.AutoSize = true;
            isps5.Location = new Point(6, 47);
            isps5.Name = "isps5";
            isps5.Size = new Size(96, 19);
            isps5.TabIndex = 1;
            isps5.TabStop = true;
            isps5.Text = "Play Station 5";
            isps5.UseVisualStyleBackColor = true;
            isps5.CheckedChanged += isps5_CheckedChanged;
            // 
            // isps4
            // 
            isps4.AutoSize = true;
            isps4.Location = new Point(6, 22);
            isps4.Name = "isps4";
            isps4.Size = new Size(96, 19);
            isps4.TabIndex = 0;
            isps4.TabStop = true;
            isps4.Text = "Play Station 4";
            isps4.UseVisualStyleBackColor = true;
            isps4.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // AddDeviceButton
            // 
            AddDeviceButton.Location = new Point(686, 211);
            AddDeviceButton.Name = "AddDeviceButton";
            AddDeviceButton.Size = new Size(75, 23);
            AddDeviceButton.TabIndex = 4;
            AddDeviceButton.Text = "AddDevice";
            AddDeviceButton.UseVisualStyleBackColor = true;
            AddDeviceButton.Click += button2_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(AddDeviceButton);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            Controls.Add(DeviceNameTxtBox);
            Controls.Add(BackButton);
            Name = "Form2";
            Text = "Form2";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BackButton;
        private TextBox DeviceNameTxtBox;
        private Label label1;
        private GroupBox groupBox1;
        private RadioButton isps5;
        private RadioButton isps4;
        private Button AddDeviceButton;
    }
}