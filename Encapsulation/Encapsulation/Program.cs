using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    class Student
    {
        private int id { get; set; }
        private string name { get; set; }
        private string department { get; set;}


        //public void setId(int id)
        //{
        //    if(id< 0)
        //    {
        //        Console.WriteLine("Id must be greater then 0");
        //    }
        //    else
        //    {
        //        this.id = id;
        //    }
        //}
        //public void setName(string name)
        //{
        //    this.name = name;
        //}
        //public void setDepartment(string department)
        //{
        //    this.department = department;
        //}
        //public int getId()
        //{
        //    return this.id;
        //}
        //public string getName()
        //{
        //    return this.name;
        //}
        //public string getDepartment()
        //{
        //    return this.department;
        //}

        public Student(int id, string name, string department)
        {
            this.id = id;
            this.name = name;
            this.department= department;
        }


        public void Details()
        {
            Console.WriteLine("id: " + id);
            Console.WriteLine("name: " + name);
            Console.WriteLine("Department: "+department);
        }
    }

    class Program
    {
        public static void Main(string[] args)
        {
            Student st1 = new Student(101,"SHAKIL", "CSE");
            Student st2 = new Student(-105," HASIB", "BBA");


            st1.Details();
            Console.WriteLine();
            st2.Details();


            Console.ReadKey();
        }
    }
}
