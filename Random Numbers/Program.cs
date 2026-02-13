using System;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Reflection.Emit;
using System.Runtime.Intrinsics.X86;
using System.Threading.Tasks;

namespace Random_Numbers
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Part1();
            Part2();
            Part3();
            Part4();
        }
        static void Part1()
        {
            int num1, num2;
            Console.WriteLine("This program generates a random number between two numbers you provide.");
            Console.WriteLine("Enter the first number: ");
            num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter the second number: ");
            num2 = Convert.ToInt32(Console.ReadLine());
            Random generator = new Random();
            Console.WriteLine("Here is Your Random Number:");
            Console.Write(generator.Next(num1, num2) + " ");

        }
        static void Part2()
        {

            int number = Random.Shared.Next(1, 11);
            int guess;
            Console.WriteLine("Try to guess the number ive picked its a number 1 to 10 ");
            guess = Convert.ToInt32(Console.ReadLine());
            if (guess == number)
            {
                Console.WriteLine("You guessed the number!");
            }
            else
            {
                Console.WriteLine($"Sorry, the number was {number}.");
                Console.WriteLine("Would you like to try again?");
                string answer = Console.ReadLine();
                if (answer.ToLower() == "yes")
                {
                    Console.Clear();
                    Part2();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Thanks for playing!");
                }
            }

        }

        static void Part3()
        {
            Console.WriteLine("Hellow would you like to roll 2 dice?");
            string answer = Console.ReadLine();
            if (answer.ToLower() == "yes")
            {
                Console.Clear();
                Random generator = new Random();
                int die1 = generator.Next(1, 7);
                int die2 = generator.Next(1, 7);
                Console.WriteLine($"You rolled a {die1} and a {die2} for a total of {die1 + die2}.");
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Thanks for playing!");
            }

        }

        static void Part4()
        {

            Console.WriteLine("Welcome to the super cool magic ball ask it anything and it shall respond!");
            string question = Console.ReadLine();
            Console.Clear();
            Console.WriteLine("The magic ball is thinking");
            Console.Clear();
            Console.WriteLine("The magic ball is thinking.");
            Thread.Sleep(500);
            Console.Clear();
            Console.WriteLine("The magic ball is thinking..");
            Thread.Sleep(500);
            Console.Clear();
            Console.WriteLine("The magic ball is thinking...");
            Thread.Sleep(500);
            Console.Clear();
            Console.WriteLine("The magic ball is thinking!");
            Thread.Sleep(500);
            Console.Clear();
            Random generator = new Random();
            int response = generator.Next(1, 21);
            if (response == 1)
            {

                Console.WriteLine("It is certain.");
            }
            else if (response == 2)
            {
                Console.WriteLine("It is decidedly so.");
            }
            else if (response == 3)
            {
                Console.WriteLine("Without a doubt.");
            }
            else if (response == 4)
            {
                Console.WriteLine("Yes - definitely.");
            }
            else if (response == 5)
            {
                Console.WriteLine("You may rely on it.");
            }
            else if (response == 6)
            {
                Console.WriteLine("As I see it, yes.");
            }
            else if (response == 7)
            {
                Console.WriteLine("Most likely.");
            }
            else if (response == 8)
            {
                Console.WriteLine("Outlook good.");
            }
            else if (response == 9)
            {
                Console.WriteLine("Yes.");
            }
            else if (response == 10)
            {
                Console.WriteLine("Signs point to yes.");
            }
            else if (response == 11)
            {
                Console.WriteLine("Concentrate and ask again.");
            }
            else if (response == 12)
            {
                Console.WriteLine("Reply hazy, try again.");
            }
            else if (response == 13)
            {
                Console.WriteLine("Ask again later.");
            }
            else if (response == 14)
            {
                Console.WriteLine("Better not tell you now.");
            }
            else if (response == 15)
            {
                Console.WriteLine("Cannot predict now.");
            }
            else if (response == 16)
            {
                Console.WriteLine("Dont count on it.");
            }
            else if (response == 17)
            {
                Console.WriteLine("My reply is no.");
            }
            else if (response == 18)
            {
                Console.WriteLine("My sources say no.");
            }
            else if (response == 19)
            {
                Console.WriteLine("Outlook not so good.");
            }
            else if (response == 20)
            {
                Console.WriteLine("Very doubtful.");
            }
            while (true)
            {
                Console.WriteLine("Would you like to ask another question?");
                string answer = Console.ReadLine();
                if (answer.ToLower() == "yes")
                {
                    Console.Clear();
                    Part4();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Thanks for playing!");
                    break;
                }
            }


        }
    }
}