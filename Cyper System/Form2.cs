using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cyper_System
{
    public partial class Form2 : Form
    {
        bool isPS4, isPS5;
        private Form1 form1;



        public Form2(Form1 fform1)
        {
            InitializeComponent();
            form1 = fform1;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            form1.Show();
            this.Close();
            form1.RefreshButtons();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            isPS4 = true;
            isPS5 = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DeviceNameTxtBox.Text))
            {
                MessageBox.Show("Please enter a device name.");
                return;
            }

            if (isPS4 && !isPS5)
            {
                var ps4 = new Playstation4(DeviceNameTxtBox.Text, form1.Cyper);
                form1.Cyper.AddDevice(ps4);
            }
            else if (isPS5 && !isPS4)
            {
                var ps5 = new Playstation5(DeviceNameTxtBox.Text, form1.Cyper);
                form1.Cyper.AddDevice(ps5);
            }
            else
            {
                MessageBox.Show("Please select a device type.");
                return;
            }

            MessageBox.Show("Device added successfully.");
        }


        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            isPS4 = false;
            isPS5 = true;
        }

        private void DeviceNameTxtBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void isps5_CheckedChanged(object sender, EventArgs e)
        {
            isPS4 = false;
            isPS5 = true;
        }
    }
}
