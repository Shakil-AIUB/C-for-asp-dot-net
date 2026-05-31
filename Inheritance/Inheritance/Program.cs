using System;

namespace InheritanceExample
{
    class Person
    {
        public int id { get; set; }
        public string name { get; set; }
        public int age { get; set; }

        public Person(int id, string name, int age)
        {
            this.id = id;
            this.name = name;
            this.age = age;
        }

        public void ShowBasicInfo()
        {
            Console.WriteLine("ID   : " + id);
            Console.WriteLine("Name : " + name);
            Console.WriteLine("Age  : " + age);
        }
    }
    class Student : Person
    {
        public string Department { get; set; }
        public double CGPA { get; set; }

        public Student(int id,string name,int age,string department,double cgpa) : base(id, name, age)
        {
            Department = department;
            CGPA = cgpa;
        }

        public void ShowStudentInfo()
        {
            Console.WriteLine("\n===== Student Information =====");

            ShowBasicInfo();

            Console.WriteLine("Department : " + Department);
            Console.WriteLine("CGPA       : " + CGPA);
        }
    }

    // ==================================
    // Teacher Class
    // ==================================
    class Teacher : Person
    {
        public string subject { get; set; }
        public double salary { get; set; }

        public Teacher(
            int id,
            string name,
            int age,
            string subject,
            double salary
        ) : base(id, name, age)
        {
            this.subject = subject;
            this.salary = salary;
        }

        public void ShowTeacherInfo()
        {
            Console.WriteLine("\n===== Teacher Information =====");

            ShowBasicInfo();

            Console.WriteLine("Subject : " + subject);
            Console.WriteLine("Salary  : " + salary);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Student st1 = new Student(101,"Shakil",24,"CSE",3.85);

            Teacher t1 = new Teacher(501,"Rahman Sir",40,"OOP",70000);

            st1.ShowStudentInfo();

            t1.ShowTeacherInfo();

            Console.ReadKey();
        }
    }
}