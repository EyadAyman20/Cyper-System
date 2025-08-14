using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;

namespace Cyper_System
{
    public partial class Form4 : Form
    {

        private Form1 form1;
        private int deviceIndex;
        Shop Cyper = new Shop();
        TimeSpan duration;
        bool isRunning = false;
        DateTime StartTime ;
        public Form4(Form1 f, int deviceIndex, Shop cyper)
        {
            InitializeComponent();

            form1 = f;
            this.deviceIndex = deviceIndex;
            Cyper = cyper;

            label1.Text = $"Device {deviceIndex + 1}";
            if (Cyper.AllDevices[deviceIndex].isps5)
                label2.Text = "Device Type : Playstation 5";
            else if (Cyper.AllDevices[deviceIndex].isps4)
                label2.Text = "Device Type : Playstation 4";
            else
                label2.Text = "Unknown Device";

            if (Cyper.AllDevices[deviceIndex].deviceStatus == DeviceStatus.Unavailable)
            {
                StartTime = Cyper.AllDevices[deviceIndex].Start_Time;
                isRunning = true;
                StartTimer(); 
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            isRunning = false;
            form1.Show();
            this.Close();
            label1.Text = $"Device {deviceIndex + 1}";
            form1.RefreshButtons();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Start_Time_Click(object sender, EventArgs e)
        {
            try
            {
                Cyper.AllDevices[deviceIndex].StartTime();
                StartTime = Cyper.AllDevices[deviceIndex].Start_Time; 
                isRunning = true;
                StartTimer(); 
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void End_Time_Click(object sender, EventArgs e)
        {
            try
            { 
            Cyper.AllDevices[deviceIndex].EndTime();
                isRunning = false;
                duration = TimeSpan.Zero;
                label3.Text = "00:00:00";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Show_Tottal_Click(object sender, EventArgs e)
        {
            Cyper.AllDevices[deviceIndex].ShowTotalPrice();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cyper.deleteDevice(Cyper.AllDevices[deviceIndex]);
            this.Close();
            form1.Show();
            form1.RefreshButtons();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        void StartTimer()
        {
            Task task = new Task(() =>
            {
                while (isRunning)
                {
                    duration = DateTime.Now - StartTime;
                    Invoke(new Action(() =>
                    {
                        label3.Text = duration.ToString(@"hh\:mm\:ss");
                    }));
                    System.Threading.Thread.Sleep(1000);
                }
            });
            isRunning = true;
            task.Start();
            
        }


    }
}

