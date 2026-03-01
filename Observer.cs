//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleApp1.hm6
//{
//    public interface IObserver
//    {
//        void Update(string currency,double rate);
//    }

//    public interface ISubject
//    {
//        void Attach(IObserver observer);
//        void Detach(IObserver observer);
//        void Notify(string currency, double rate);
//    }

//    public class CurrencyExchange : ISubject
//    {
//        private List<IObserver> observers = new List<IObserver>();
//        private Dictionary<string, double> rates = new Dictionary<string, double>();

//        public void Attach(IObserver observer)
//        {
//            observers.Add(observer);
//        }
//        public void Detach(IObserver observer)
//        {
//            observers.Remove(observer);
//        }

//        public void Notify(string currency,double rate)
//        {
//            foreach(var observer in observers)
//                observer.Update(currency, rate);
//        }
//        public void SetRate(string currency,double rate)
//        {
//            rates[currency] = rate;
//            Console.WriteLine($"Exchange updated: {currency} = {rate}");

//            Notify(currency, rate);
//        }
//    }

//    public class BankObserver: IObserver
//    {
//        public void Update(string currency,double rate)
//        {
//            Console.WriteLine($"Bank received update: {currency} rate = {rate}");
//        }
//    }

//    public class InvestorObserver : IObserver
//    {
//        public void Update(string currency,double rate)
//        {
//            if (rate > 500)
//                Console.WriteLine($"investor alert:{currency} is expensive!");
//            else
//                Console.WriteLine($"Investor noted new rate for {currency}");
//        }
//    }

//    public class MobileAppObserver: IObserver
//    {
//        public void Update(string currency,double rate)
//        {
//            Console.WriteLine($"Mobile App notification: {currency} -> {rate}");
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            CurrencyExchange exchange = new CurrencyExchange();

//            IObserver bank = new BankObserver();
//            IObserver investor = new InvestorObserver();
//            IObserver mobile = new MobileAppObserver();

//            exchange.Attach(bank);
//            exchange.Attach(investor);
//            exchange.Attach(mobile);

//            exchange.SetRate("USD", 480);
//            Console.WriteLine();

//            exchange.SetRate("EUR", 520);
//            Console.WriteLine();

//            exchange.Detach(investor);

//            exchange.SetRate("BTC", 65000);
//        }
//    }
//}
