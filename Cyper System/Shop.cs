using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyper_System
{
    public class Shop
    {

        public List<Playstation4> PS4Devices { get; set; } = new();
        public List<Playstation5> PS5Devices { get; set; } = new();
        public List<Device> AllDevices { get; set; } = new();
        public double ps4hourprice { get; set; }
        public double ps5hourprice { get; set; }
        public int deviceCount { get; set; }


        public Shop()
        {
            PS4Devices = new List<Playstation4>();
            PS5Devices = new List<Playstation5>();
        }

        public static string History = "Payments History :";
        string history
        {
            get
            {
                return History;
            }
            set
            {
                History = value;
            }
        }
        public static double TotalProfit = 0;
        double totalProfit
        {
            get
            {
                return TotalProfit;
            }
            set
            {
                TotalProfit = value;
            }
        }

        public void AddDevice(Device device)
        {
            if (device is Playstation4 ps4)
            {
                PS4Devices.Add(ps4);
                AllDevices.Add(ps4);
                deviceCount++;
            }
            else if (device is Playstation5 ps5)
            {
                PS5Devices.Add(ps5);
                AllDevices.Add(ps5);
                deviceCount++;
            }
            else
            {
                throw new ArgumentException("Invalid device type.");
            }
        }
        public void deleteDevice(Device device)
        {
            if (device is Playstation4 ps4)
            {
                PS4Devices.Remove(ps4);
                AllDevices.Remove(ps4);
                deviceCount--;
            }
            else if (device is Playstation5 ps5)
            {
                PS5Devices.Remove(ps5);
                AllDevices.Remove(ps5);
                deviceCount--;
            }
            else
            {
                throw new ArgumentException("Invalid device type.");
            }
        }
        public void ShowTotalPrice()
        {
            if (totalProfit > 0)
            {
                Console.WriteLine($"Total Profit: {totalProfit} Egp");
            }
            else
            {
                Console.WriteLine("No payments have been made yet.");
            }
        }
        public void ShowHistory()
        {
            if (!string.IsNullOrEmpty(History))
            {
                MessageBox.Show(History);
            }
            else
            {
                MessageBox.Show("No payment history available.");
            }
        }
    }
}
