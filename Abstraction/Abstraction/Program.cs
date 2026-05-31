using System;

namespace AbstractClassExample
{
    abstract class Vehicle
    {
        public string brand { get; set; }
        public string model { get; set; }
        public Vehicle(string brand, string model)
        {
            this.brand = brand;
            this.model = model;
        }

        // Normal Method
        public void ShowInfo()
        {
            Console.WriteLine("Brand : " + brand);
            Console.WriteLine("Model : " + model);
        }
        public abstract void Start();
    }
    class Car : Vehicle
    {
        public Car(string brand, string model): base(brand, model)
        {}
        public override void Start()
        {
            Console.WriteLine("Car Engine Started");
        }
    }
    class Bike : Vehicle
    {
        public Bike(string brand, string model): base(brand, model)
        {}
        public override void Start()
        {
            Console.WriteLine("Bike Engine Started");
        }
    }
    class Bus : Vehicle
    {
        public Bus(string brand, string model): base(brand, model)
        {}
        public override void Start()
        {
            Console.WriteLine("Bus Engine Started");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Vehicle car = new Car("Toyota", "Corolla");

            Vehicle bike = new Bike("Yamaha", "R15");

            Vehicle bus = new Bus("Volvo", "B11R");

            Console.WriteLine("===== Car =====");
            car.ShowInfo();
            car.Start();

            Console.WriteLine();

            Console.WriteLine("===== Bike =====");
            bike.ShowInfo();
            bike.Start();

            Console.WriteLine();

            Console.WriteLine("===== Bus =====");
            bus.ShowInfo();
            bus.Start();

            Console.ReadKey();
        }
    }
}