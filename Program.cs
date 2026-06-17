using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearnCS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            int a = 10;
            int b = 1;
            Console.WriteLine($"a + b = {a + b}");

            string[] car = new string[3];
            car[0] = "Volvo";
            car[1] = "BMW";
            car[2] = "Ford";
            Console.WriteLine($"First car: {car[0]}");
            Console.WriteLine($"Second car: {car[1]}");
            Console.WriteLine($"Third car: {car[2]}");
        }
    }
}
