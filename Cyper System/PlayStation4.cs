using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyper_System
{
    public class Playstation4 : Device
    {
        public string DeviceName;
        public static double hour_Price;
        
        
        public double Hour_price
        {
            get { return hour_Price; }
            set
            {
                if (value > 0)
                {
                    hour_Price = value;
                }
                else
                {
                    throw new ArgumentException("Hour price must be greater than zero.");
                }
            }
        }

        public Playstation4(string name ,Shop cyper)
        {
            DeviceName = name;
            deviceStatus = DeviceStatus.Available;
            Hour_price = cyper.ps4hourprice ;
            isps4 = true;
            isps5 = false;
        }
        public override void StartTime()
        {
            if (deviceStatus == DeviceStatus.Available)
            {
                duration = new TimeSpan(0, 0, 0);
                Start_Time = DateTime.Now;
                deviceStatus = DeviceStatus.Unavailable;
                TotalPrice = 0;
            }
            else
            {
                throw new InvalidOperationException("Device is currently in use.");
            }
        }
        public override void EndTime()
        {
            if (deviceStatus == DeviceStatus.Unavailable)
            {
                End_Time = DateTime.Now;
                deviceStatus = DeviceStatus.Available;
                TimeSpan duration = End_Time - Start_Time;
                TotalPrice = duration.TotalHours * Hour_price;
                Shop.TotalProfit += TotalPrice;
                MessageBox.Show(TotalPrice .ToString("C"), "Total Price");
                Shop.History += $"\n{Start_Time} - {End_Time} | Duration: {duration.TotalMinutes} Minutes | Total Price: {TotalPrice:Egp}";
            }
            else
            {
                throw new InvalidOperationException("Device is not currently in use.");
            }
        }
        public override void ShowTotalPrice()
        {
            if (deviceStatus == DeviceStatus.Available)
            {
                MessageBox.Show($"Total Price: {TotalPrice}");
            }
            else
            {
                throw new InvalidOperationException("Device is currently in use. Please end the session to see the total price.");
            }
        }
    }
}
