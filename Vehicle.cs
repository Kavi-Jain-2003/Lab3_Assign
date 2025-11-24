using System;

namespace VehicleExample
{
    // Base class
    public class Vehicle
    {
        public string Brand { get; set; }

        public void StartEngine()
        {
            Console.WriteLine($"{Brand}'s engine started.");
        }

        public void StopEngine()
        {
            Console.WriteLine($"{Brand}'s engine stopped.");
        }
    }
}
