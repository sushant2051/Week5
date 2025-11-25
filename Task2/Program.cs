using System;

namespace VehicleApp
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public int Speed { get; set; }
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} is stopping.");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Speed: {Speed} km/h");
        }
    }

    public class Car : Vehicle
    {
        public int Seats { get; set; }

        public Car(string brand, int speed, int seats)
        {
            Brand = brand;
            Speed = speed;
            Seats = seats;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo(); 
            Console.WriteLine($"Seats: {Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; set; }

        public Motorcycle(string brand, int speed, bool hasSidecar)
        {
            Brand = brand;
            Speed = speed;
            HasSidecar = hasSidecar;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Has Sidecar: {HasSidecar}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Car myCar = new Car("Toyota", 120, 5);
            myCar.Start();
            myCar.DisplayInfo();
            myCar.Stop();
            Console.WriteLine();

            Motorcycle myMotorcycle = new Motorcycle("Harley-Davidson", 100, true);
            myMotorcycle.Start();
            myMotorcycle.DisplayInfo();
            myMotorcycle.Stop();
        }
    }
}