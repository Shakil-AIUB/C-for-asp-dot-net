using System;

namespace InterfaceExample
{
    interface IPayment
    {
        void Pay(double amount);
    }

    class BkashPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Bkash Payment Successful: {amount} TK");
        }
    }


    class NagadPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Nagad Payment Successful: {amount} TK");
        }
    }
    class RocketPayment : IPayment
    {
        public void Pay(double amount)
        {
            Console.WriteLine($"Rocket Payment Successful: {amount} TK");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            IPayment payment1 = new BkashPayment();

            IPayment payment2 = new NagadPayment();

            IPayment payment3 = new RocketPayment();

            payment1.Pay(500);

            payment2.Pay(1000);

            payment3.Pay(1500);

            Console.ReadKey();
        }
    }
}