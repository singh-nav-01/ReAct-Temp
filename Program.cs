
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace LegacyBank
{
    public class Program
    {
        private static List<decimal> transactions = new List<decimal>();

        public static void Deposit(decimal amount)
        {
            transactions.Add(amount);
            Console.WriteLine($"Deposited: RM {amount}");
        }

        public static async Task<string> DownloadStatement(string url)
        {
            using HttpClient client = new HttpClient();
            return await client.GetStringAsync(url);
        }

        public static void ValidateCustomer(string customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }
        }

        public static void PrintProcessId()
        {
            Console.WriteLine(
                System.Diagnostics.Process.GetCurrentProcess().Id
            );
        }

        public static async Task Main(string[] args)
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

            Console.WriteLine($"Total balance: RM {total}");

            // TODO(modernize): Consider awaiting DownloadStatement if needed to avoid unused async in original Main
        }
    }
}
