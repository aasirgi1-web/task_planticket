using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    internal class Planticket
    {
        private string origin;
        private string destination;
        private int cost;
        private string currency;


        public string Origin
        {
            get { return origin; }
            set { origin = value; }


        }


        public string Destination
        {
            get { return  destination; }
            set {  destination = value; }

        }

        public int Cost
        {
            get { return cost;}
            set { cost = value; }
            
        }

        public string Currency
        {
            get { return currency;}
            set { currency = value; }
        }

        public void PrintSumary()
        {
            // Convert between USD and IDR (rupiah). Use case-insensitive comparisons.
            if (string.Equals(currency, "USD", StringComparison.OrdinalIgnoreCase))
            {
                double rupiah = cost * 15000.0;
                Console.WriteLine($"Convert to rupiah: {rupiah}");
            }
            else if (string.Equals(currency, "IDR", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(currency, "RUPIAH", StringComparison.OrdinalIgnoreCase))
            {
                double dolar = cost / 15000.0;
                Console.WriteLine($"Convert to Dollar: {dolar}");
            }
            else
            {
                Console.WriteLine($"Currency not recognized: {currency}");
            }

            Console.WriteLine();



        }





    }
}
