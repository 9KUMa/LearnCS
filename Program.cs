using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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

            //List
            List<int> numbers = new List<int>();
            numbers.Add(1);
            numbers.Add(2121);
            numbers.Add(233);
            Console.WriteLine($"First number: {numbers[0]}");
            Console.WriteLine($"Second number: {numbers[1]}");
            Console.WriteLine($"Third number: {numbers[2]}");
            numbers.Remove(2121);
            Console.WriteLine($"After removing 2121, second number: {numbers[1]}");
            numbers.Add(21);
            numbers[0] = numbers[1] + numbers[2];
            Console.WriteLine($"After changing first number, first number: {numbers[0]}");

            //Dictionary
            Dictionary<string, float> products = new Dictionary<string, float>();
            products.Add("Apple", 1.2f);
            products.Add("Banana", 0.5f);
            products.Add("Orange", 0.8f);
            Console.WriteLine($"Price of Apple: {products["Apple"]}");
            Console.WriteLine($"Price of Banana: {products["Banana"]}");


            Console.WriteLine($"Price of Orange: {products["Orange"]}");
            if (a > b) Console.WriteLine("a is greater than b");

            if (products.Count > 0)
            {
                Console.WriteLine("Products are available");
            }
            else Console.WriteLine("No products available");

            int age = 16;
            if (age <= 18) Console.WriteLine("You are a minor");
            else if (age >= 12) Console.WriteLine("You are a teenager");
            else Console.WriteLine("You are an adult");


            Char grade = 'B';
            switch (grade)
            {
                case 'A':
                    Console.WriteLine("Excellent!");
                    break;
                case 'B':
                    Console.WriteLine("Well done");
                    break;
                case 'C':
                    Console.WriteLine("Good");
                    break;
                case 'D':
                    Console.WriteLine("You passed");
                    break;
                case 'F':
                    Console.WriteLine("Better try again");
                    break;
                default:
                    Console.WriteLine("Invalid grade");
                    break;
            }


            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"For loop iteration: {i}");
            }

            bool isTrue = true;
            int counter = 0;
            while (isTrue)
            {
                Console.WriteLine("While loop iteration");
                if (counter > 10)
                {
                    isTrue = false;
                }
                counter++;
            }


            foreach (string c in car)
            {
                Console.WriteLine($"Car: {c}");
            }


            //Functions
            string Hello(string name = "eiei") { return $"Hlello, {name}!"; }

            string h = Hello("Yuuma");
            Console.WriteLine(h);
            Console.WriteLine(Hello("Kuma"));
            Console.WriteLine(Hello());


            string NumberComparison(int x, int y)
            {
                if (x > y) return $"{x} is greater than {y}";
                else if (x < y) return $"{x} is less than {y}";
                else return $"{x} is equal to {y}";
            }
            Console.WriteLine(NumberComparison(10, 5));

            void NumberCompar(int x, int y)
            {
                Console.WriteLine("void");
                if (x > y) Console.WriteLine($"{x} is greater than {y}");
                else if (x < y) Console.WriteLine($"{x} is less than {y}");
                else Console.WriteLine($"{x} is equal to {y}");
            }
            NumberCompar(1, 5);

            List<Player> players = new List<Player>();

            for (int i = 0; i < 10; i++) { players.Add(new Player()); } // add 10 default players to the list

            

            players.Add(new Player("Yuuma", 10, 100));
            players.Add(new Player("Kuma", 20, 200));
            players.Add(new Player("Miku", 30, 300));

            /*
            players[0].Name = "Yuuma";
            players[1].Name = "Kuma";
            players[2].Name = "Miku";

            players[0].Level = 10;
            players[1].Level = 20;
            players[2].Level = 30;*/

            foreach (Player p in players)
            {
                Console.WriteLine($"Player name: {p.Name}, level: {p.Level}, health: {p.Health}");

            }
        }
    }

    class Player
    {
        string name;
        int level;
        int health;


        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public int Level
        {
            get { return level; }
            set { level = value; }
        }

        public int Health
        {
            get { return health; }
            set { health = value; }
        }

        //Constructor
        public Player(string name = "Unknown", int level = 1, int health = 100)
        {
            this.name = name;
            this.level = level;
            this.health = health;
        }
    }
}
