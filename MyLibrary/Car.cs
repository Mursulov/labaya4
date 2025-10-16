using System;
namespace MyLibrary
{
    public class Car
    {
        public string Name { get; set; }
        public int Year { get; set; }
        public int MaxSpeed { get; set; }

        public Car(string name, int year, int maxSpeed)
        {
            Name = name; Year = year; MaxSpeed = maxSpeed;
        }

        public override string ToString() => $"{Name} ({Year}) - {MaxSpeed} km/h";
    }
}
