using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectronicDevices;
using Electronic_Devices.models;

    public class Control : IControl
    {
        public void PowerOn()
        {
            Console.WriteLine("TV is now ON");
        }

        public void PowerOff()
        {
            Console.WriteLine("TV is now OFF");
        }

        public void VolumeUp()
        {
            Console.WriteLine("Volume increased");
        }

        public void VolumeDown()
        {
            Console.WriteLine("Volume decreased");
        }

        public void Mute()
        {
            Console.WriteLine("TV is muted");
        }

        public void ChangeChannel(int channelNumber)
        {
            Console.WriteLine($"Channel changed to {channelNumber}");
        }

        public void NextChannel()
        {
            Console.WriteLine("Moved to next channel");
        }

        public void PreviousChannel()
        {
            Console.WriteLine("Moved to previous channel");
        }

        public void OpenMenu()
        {
            Console.WriteLine("Menu opened");
        }

        public void CloseMenu()
        {
            Console.WriteLine("Menu closed");
        }
    }

