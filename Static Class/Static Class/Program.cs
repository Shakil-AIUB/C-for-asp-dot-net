using System;

namespace StaticMethodExample
{
    class Calculator{
        public static int Add(int a, int b)
        {
            return a + b;
        }

        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        public static int Multiply(int a, int b)
        {
            return a * b;
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine(Calculator.Add(10, 20));

            Console.WriteLine(Calculator.Subtract(20, 10));

            Console.WriteLine(Calculator.Multiply(10, 5));

            Console.ReadKey();
        }
    }
}