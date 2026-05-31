using System;

namespace DIPExample
{
    interface IMessageService
    {
        void Send(string message);
    }

    class EmailService : IMessageService
    {
        public void Send(string message)
        {
            Console.WriteLine(
                "Email Sent : " + message);
        }
    }

    class SmsService : IMessageService
    {
        public void Send(string message)
        {
            Console.WriteLine(
                "SMS Sent : " + message);
        }
    }

    class Notification
    {
        private IMessageService service;

        public Notification(
            IMessageService service)
        {
            this.service = service;
        }

        public void SendNotification(
            string message)
        {
            service.Send(message);
        }
    }

    class Program
    {
        static void Main()
        {
            IMessageService email = new EmailService();

            Notification n1 = new Notification(email);

            n1.SendNotification("Welcome by Email");

            Console.WriteLine();

            IMessageService sms = new SmsService();

            Notification n2 = new Notification(sms);

            n2.SendNotification("Welcome by SMS");

            Console.ReadKey();
        }
    }
}