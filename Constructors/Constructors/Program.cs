using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Constructors
{
    class Employee
    {
        public int id;
        public string name;
        public string department;
        public double salary;


        public Employee()
        {
            Console.WriteLine("Default constructor called");

            id = 0;
            name = "Unknowned";
            department = "Not assigned";
            salary = 0;
        }

        public Employee(int id, string name)
        {
            Console.WriteLine("parameterized constructor called");
            this.id = id;
            this.name = name;
            department = "Not assigned";
            salary = 0;
        }

        public Employee(int id, string name, string department, double salary)
        {
            Console.WriteLine("Parameterized Constructor (4 Parameters)");

            this.id = id;
            this.name = name;
            this.department = department;
            this.salary = salary;
        }

        public void DisplayEmployee()
        {
            Console.WriteLine("\nEmployee Information");
            Console.WriteLine("--------------------");
            Console.WriteLine("ID         : " + id);
            Console.WriteLine("Name       : " + name);
            Console.WriteLine("Department : " + department);
            Console.WriteLine("Salary     : " + salary);
        }

    }
    class Program
    {
        public static void Main(string[] args)
        {
            Employee em = new Employee();

            em.id = 1;
            em.name = "Shakil";
            em.department = "Marketing";
            em.salary = 25000;

            em.DisplayEmployee();

            Employee emp2 = new Employee(101,"Shakil");

            emp2.DisplayEmployee();

            // ===========================
            // Constructor with 4 Parameters
            // ===========================
            Employee emp3 = new Employee(102,"Rahim","Software Engineering",50000);

            emp3.DisplayEmployee();

            Console.ReadKey();


        }
    }
}
