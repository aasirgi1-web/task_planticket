using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Planticket ticket1 = new Planticket();

            ticket1.Origin = "JOGJA";
            ticket1.Destination = "PKU";
            ticket1.Cost = 100;
            ticket1.Currency = "USD";

            Console.WriteLine($"Origin : {ticket1.Origin}");
            Console.WriteLine($"Destination: {ticket1.Destination}");
            Console.WriteLine($"cost: {ticket1.Cost} ({ticket1.Currency}");
            ticket1.PrintSumary();

            Planticket ticket2 = new Planticket();

            ticket2.Origin = "JOGJA";
            ticket2.Destination = "PKU";
            ticket2.Cost = 100;
            ticket2.Currency = "USD";

            Console.WriteLine($"Origin : {ticket2.Origin}");
            Console.WriteLine($"Destination: {ticket2.Destination}");
            Console.WriteLine($"cost: {ticket2.Cost} ({ticket2.Currency}");
            ticket1.PrintSumary();












        }
    }
}
