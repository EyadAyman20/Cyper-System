using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Cyper_System
{
    public partial class Form3 : Form
    {
        private Form1 form1;
        public Form3(Form1 fform1)
        {
            InitializeComponent();
            this.form1 = fform1;
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            form1.Show();
            this.Close();
            form1.RefreshButtons();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!isps4 && !isps5)
            {
                MessageBox.Show("Please select a device type.");
                return;
            }
            else if (isps4 && !isps5)
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Please enter a price.");
                    return;
                }
                if (!double.TryParse(textBox1.Text, out double price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid positive number for the price.");
                    return;
                }
                form1.Cyper.ps4hourprice = double.Parse(textBox1.Text);
                MessageBox.Show("PS4 hour price set successfully.");
            }
            else if (isps5 && !isps4)
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("Please enter a price.");
                    return;
                }
                if (!double.TryParse(textBox1.Text, out double price) || price < 0)
                {
                    MessageBox.Show("Please enter a valid positive number for the price.");
                    return;
                }
                form1.Cyper.ps5hourprice = double.Parse(textBox1.Text);
                MessageBox.Show("PS5 hour price set successfully.");
            }
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            isps5 = true;
            isps4 = false;
        }
        private bool isps4, isps5 = false;

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            isps5 = false;
            isps4 = true;
        }
    }
}
