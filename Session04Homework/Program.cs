using System.Security.Cryptography;
using System.Threading.Channels;

namespace Session04Homework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //======== Exercise 1 =============
            Console.Write("Enter first number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second number: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine($"a == b : {a == b}");
            Console.WriteLine($"a != b : {a != b}");
            Console.WriteLine($"a > b  : {a > b}");
            Console.WriteLine($"a < b  : {a < b}");
            Console.WriteLine($"a >= b : {a >= b}");
            Console.WriteLine($"a <= b : {a <= b}");
            if (a > b)
                Console.WriteLine($"Result: {a} is bigger than {b} ");
            else if (a < b)
                Console.WriteLine($"Result: {b} is bigger than {a} ");
            else
                Console.WriteLine($"Result: Both numbers are equal");
            //======== Exercise 2 =============
            Console.Write("Enter your grade (0 _ 100): ");
            int garde = Convert.ToInt32(Console.ReadLine());
            if (garde < 0 || garde > 100)
            {
                Console.WriteLine("Invalid grade! ");
            }
            else if (garde > 90)
            {
                Console.WriteLine("A ");
            }
            else if (garde > 80)
            {
                Console.WriteLine("B ");
            }
            else if (garde > 70)
            {
                Console.WriteLine("C ");
            }
            else if (garde > 60)
            {
                Console.WriteLine("D ");
            }
            else
            {
                Console.WriteLine("F ");
            }
            //======== Exercise 3 =============
            Console.Write("Username: ");
            string correctUser = Console.ReadLine();
            Console.Write("Password: ");
            string correctPass = Console.ReadLine();
            if (correctUser == "admin" && correctPass == "1234")
            {
                Console.WriteLine("Welcome, admin!");
            }
            else
                Console.WriteLine("Wrong username or password.");
            //======== Exercise 4 =============
            Console.Write("Enter a day: ");
            string day = Console.ReadLine();
            if (day == "Friday" || day == "Saturday")
            {
                Console.WriteLine($"{day} is weekend");

            }
            else
            {
                Console.WriteLine($"{day} is work day");
            }
           // ======== Exercise 5 =============
            Console.Write("Enter temperature: ");
            int temp = Convert.ToInt32(Console.ReadLine());
            if (temp <= 0)
            {
                Console.WriteLine("Weather: Freezing");
            }
            else if (temp >= 0 && temp <= 15)
            {
                Console.WriteLine("Weather: Cold");
            }
            else if (temp >= 16 && temp <= 25)
            {
                Console.WriteLine("Weather: Nice");
            }
            else
            {
                Console.WriteLine("Weather: Hot");
            }
            bool isComfortable = temp >= 18 && temp <= 24;
            if (!isComfortable)
            {
                Console.WriteLine("Tip: adjust the AC.");
            }
            else
            {
                Console.WriteLine("Perfect temperature!");
            }
           // ======== Exercise 6 =============
            Console.Write("Enter your age: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Category: ");
            int price;
            string category;
            if (age >= 0 && age <= 4)
            {
                category = "Baby";
                price = 0;
            }
            else if (age > 4 && age <= 12)
            {
                category = "Child";
                price = 3;
            }
            else if (age > 12 && age <= 59)
            {
                category = "Adult";
                price = 7;
            }
            else
            {
                category = "Seenior";
                price = 4;
            }
            Console.WriteLine($"{category}");
            Console.Write("Do you have a student card? (Yes/No): ");
            string answer = Console.ReadLine();
            if (answer == "Yes" && category == "Adult")
            {
                Console.WriteLine("Student discount applied: -2$");
                Console.WriteLine($"Total price : {price - 2}");
            }
            else
                Console.WriteLine($"Total price : {price}$");
           // ======== Exercise * =============
            Console.Write("Enter a whole number: ");
            int num = Convert.ToInt32(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine($"{num} is even");
                if (num % 5 == 0)
                {
                    Console.WriteLine($"{num} is a multiple of 5.");
                }
                else
                {
                    Console.WriteLine($"{num} isn't a multiple of 5.");
                }
            }
            else
            {
                Console.WriteLine($"{num} is odd");
                if (num % 5 == 0)
                {
                    Console.WriteLine($"{num} is a multiple of 5.");
                }
                else
                {
                    Console.WriteLine($"{num} isn't a multiple of 5.");
                }
            }
            Console.ReadKey();
        }
    }
}
