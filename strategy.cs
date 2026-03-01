//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1.hm6
//{
//    public interface IPaymentStrategy
//    {
//        void Pay(double amount);
//    }

//    public class CreditCardPayment : IPaymentStrategy
//    {
//        public void Pay(double amount)
//        {
//            Console.WriteLine($"Payment {amount} using Credit Card");
//        }
//    }

//    public class PayPalPayment : IPaymentStrategy
//    {
//        public void Pay(double amount)
//        {
//            Console.WriteLine($"Payment {amount} using PayPal");
//        }
//    }

//    public class CryptoPayment : IPaymentStrategy
//    {
//        public void Pay(double amount)
//        {
//            Console.WriteLine($"Payment {amount} using Cryptocurrency");
//        }
//    }

//    public class PaymentContext
//    {
//        private IPaymentStrategy _paymentStrategy;
//        public void SetStrategy(IPaymentStrategy strategy)
//        {
//            _paymentStrategy = strategy;
//        }

//        public void ExecutePayment(double amount)
//        {
//            if(_paymentStrategy == null)
//            {
//                Console.WriteLine("Payment strategy not selected");
//                return;
//            }

//            _paymentStrategy.Pay(amount);
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            PaymentContext context = new PaymentContext();

//            Console.WriteLine("Choose payment method:");
//            Console.WriteLine("1 - Credit Card");
//            Console.WriteLine("2 - PayPal");
//            Console.WriteLine("3 - Cryptocurrency");

//            string choice = Console.ReadLine();

//            switch (choice)
//            {
//                case "1":
//                    context.SetStrategy(new CreditCardPayment());
//                    break;

//                case "2":
//                    context.SetStrategy(new PayPalPayment());
//                    break;
//                case "3":
//                    context.SetStrategy (new CryptoPayment());
//                    break;
//                default:
//                    Console.WriteLine("Invalid choice");
//                    return;   
//            }

//            Console.Write("Enter payment amount:");
//            double amount = Convert.ToDouble(Console.ReadLine());

//            context.ExecutePayment(amount);
//        }
//    }

//}