using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Homework4
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Enter number of coffee cups: ");
            int cups = int.Parse(Console.ReadLine());

            Console.Write("Enter price per cup: ");
            double price = double.Parse(Console.ReadLine());

            double total = cups * price;
            double discount;

            if (cups == 2)
                discount = total * 0.10;
            else if (cups == 4)
                discount = total * 0.20;
            else
                discount = total * 0.30;

            double finalAmount = total - discount;

            Console.WriteLine("Total Amount after discount: " + finalAmount);
        }
    }
}
