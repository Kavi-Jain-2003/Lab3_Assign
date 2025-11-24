using System;

namespace VehicleExample
{
    // Sealed class: cannot be inherited
    public sealed class Car : Vehicle
    {
        public string Model { get; set; }

        public void Honk()
        {
            Console.WriteLine($"{Brand} {Model} is honking: Beep Beep!");
        }
    }
}
