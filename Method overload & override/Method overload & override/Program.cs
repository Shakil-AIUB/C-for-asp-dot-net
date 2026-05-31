using System;

namespace EmployeeSalarySystem
{
    class Employee
    {
        public string Name { get; set; }

        public Employee(string name)
        {
            Name = name;
        }

        public virtual double CalculateSalary()
        {
            return 0;
        }
    }

    class Developer : Employee
    {
        public Developer(string name): base(name)
        {
        }

        public override double CalculateSalary()
        {
            return 50000;
        }
    }

    class Manager : Employee
    {
        public Manager(string name): base(name)
        {
        }

        public override double CalculateSalary()
        {
            return 80000;
        }
    }

    class Intern : Employee
    {
        public Intern(string name): base(name)
        {
        }

        public override double CalculateSalary()
        {
            return 15000;
        }
    }

    class Program
    {
        static void Main()
        {
            Employee[] employees =
            {
                new Developer("Shakil"),
                new Manager("Rahim"),
                new Intern("Hasib")
            };

            foreach (Employee emp in employees)
            {
                Console.WriteLine($"{emp.Name} Salary = {emp.CalculateSalary()}"
                );
            }

            Console.ReadKey();
        }
    }
}