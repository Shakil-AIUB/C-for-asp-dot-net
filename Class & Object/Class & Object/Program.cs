using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarShowroomSystem
{

    class Car
    {
        public string company;
        public string name;
        public string model;
        public double price;

        public void DisplayDetails()
        {
            System.Console.WriteLine("Company name: " + company);
            System.Console.WriteLine("Car model: " + name);
            System.Console.WriteLine("Model Year: " + model);
            System.Console.WriteLine("Car price: " + price);
        }

        public void DiscountPrice(double percentage)
        {
            double discountPrice = price * percentage / 100;
            price = price - discountPrice;

            Console.WriteLine($"{percentage}% already applied");
            Console.WriteLine();
        }


    }


    class Program
    {
        static void Main(string[] args)
        {
            
            Car car1 = new Car();

            car1.company = "Honda";
            car1.name = "Honda Accord";
            car1.model = "2020";
            car1.price = 28000;

            Car car2 = new Car();

            car2.company = "Toyota";
            car2.name = "Toyota Supra";
            car2.model = "2024";
            car2.price = 35000;

            Console.WriteLine("Before discount");
            car1.DisplayDetails();
            Console.WriteLine();
            car2.DisplayDetails();
            Console.WriteLine();

            car1.DiscountPrice(15);
            car2.DiscountPrice(20);
            Console.WriteLine("After Discount");

            car1.DisplayDetails();
            Console.WriteLine();
            car2.DisplayDetails();




            Console.ReadKey();
        }
    }
}