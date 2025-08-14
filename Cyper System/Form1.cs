using System.Text.Json;
using System.IO;
namespace Cyper_System
{
    public partial class Form1 : Form
    {

        public Shop Cyper = new Shop();
        public List<Button> devices = new List<Button>();


        public Form1()
        {
            InitializeComponent();
            devices.Add(button4);
            devices.Add(button6);
            devices.Add(button7);
            devices.Add(button8);
            devices.Add(button9);
            devices.Add(button10);
            devices.Add(button11);
            devices.Add(button12);
            devices.Add(button13);
            devices.Add(button14);
            devices.Add(button15);
            devices.Add(button16);
            devices.Add(button17);
            devices.Add(button18);
            devices.Add(button19);
            devices.Add(button20);
            devices.Add(button21);
            devices.Add(button22);
            RefreshButtons();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(this);
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(this);
            form3.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 0, Cyper);
            form4.Show();
            this.Hide();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            RefreshButtons();
           
        }

        private void ShopHistory_Click(object sender, EventArgs e)
        {
            Cyper.ShowHistory();
        }

        private void backgroundWorker1_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            RefreshButtons();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 1, Cyper);
            form4.Show();
            this.Hide();
        }
        
        private void button7_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 2, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 3, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 4, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 5, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 6, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 7, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 8, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 9, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 10, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 11, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 12, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 13, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button19_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 14, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button20_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 15, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 16, Cyper);
            form4.Show();
            this.Hide();
        }

        private void button22_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4(this, 17, Cyper);
            form4.Show();
            this.Hide();
        }
        public void RefreshButtons()
        {
            int i = 1;
            while (i <= Cyper.AllDevices.Count)
            {
                devices[i - 1].Show();
                if (Cyper.AllDevices[i -1].deviceStatus == DeviceStatus.Available)
                {
                 devices[i - 1].BackColor = Color.Lime;
                }
                else
                {
                    devices[i - 1].BackColor = Color.Red;
                }
                    i++;
            }
            while (i <= devices.Count)
            {
                devices[i - 1].Hide();
                i++;
            }
        }
    }
}
