
using System;

namespace AbstractVehicleApp
{
    public abstract class Vehicle
    {

        public abstract void StartEngine();
        public abstract void StopEngine();


        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Car engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Car engine stopped.");
        }
    }

    public class Bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("Bike engine started.");
        }

        public override void StopEngine()
        {
            Console.WriteLine("Bike engine stopped.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Car myCar = new Car();
            myCar.Display();
            myCar.StartEngine();
            myCar.StopEngine();
            Console.WriteLine();


            Bike myBike = new Bike();
            myBike.Display();
            myBike.StartEngine();
            myBike.StopEngine();
        }
    }
}