using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cyper_System
{


    public enum DeviceStatus
    {
        Available, Unavailable
    }
    public abstract class Device
    {
        public DeviceStatus deviceStatus = DeviceStatus.Available;
        public DateTime Start_Time;
        public DateTime End_Time;
        public TimeSpan duration;
        public double TotalPrice;
        public bool isps4;
        public bool isps5;
        public Device()
        {
            deviceStatus = DeviceStatus.Available;
            TotalPrice = 0;
        }
        

        public abstract void StartTime();
        public abstract void EndTime();
        public abstract void ShowTotalPrice();
    }
}
