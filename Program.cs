
using System;
using System.Collections;
using System.Net;
using System.Threading;

namespace LegacyBank
{
    public class Program
    {
        private static ArrayList transactions = new ArrayList();

        public static void Deposit(decimal amount)
        {
            transactions.Add(amount);
            Console.WriteLine("Deposited: RM " + amount);
        }

        public static string DownloadStatement(string url)
        {
            using (WebClient client = new WebClient())
            {
                return client.DownloadString(url);
            }
        }

        public static void ValidateCustomer(string customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException("customer");
            }
        }

        public static void PrintProcessId()
        {
            Console.WriteLine(
                System.Diagnostics.Process.GetCurrentProcess().Id
            );
        }

        public static void Main(string[] args)
        {
            ValidateCustomer("Synthetic Customer");

            Deposit(1000);
            Deposit(500);
            Deposit(250);

            decimal total = 0;

            foreach (decimal amount in transactions)
            {
                total += amount;
            }

            PrintProcessId();

            Console.WriteLine("Total balance: RM " + total);
        }
    }
}
