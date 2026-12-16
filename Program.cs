
namespace program
{
    using static System.Console;
    using System;

    internal class Program
    {
        static void Main(string[] args)
        {
            // Calls the welcome method.
            WelcomeStatement();

            // Calls the magic number method.
            int secretNumber = 7;
            MagicNumber(secretNumber);

            // Collects two numbers from the user.
            Write("Enter the length: ");
            double length = Convert.ToDouble(ReadLine());

            Write("Enter the width: ");
            double width = Convert.ToDouble(ReadLine());

            // Calls the area method.
            FindArea(length, width);

            // Calls the tax rate method.
            double taxRate = localTaxRate();

            WriteLine("Your local tax rate is " + taxRate + "%");
        }

        // Method with no parameters or return value.
        static void WelcomeStatement()
        {
            WriteLine("Welcome to My Method Examples");
        }

        // Method with one parameter.
        static void MagicNumber(int secretNumber)
        {
            WriteLine("My magic number is " + secretNumber);
        }

        // Method with two parameters.
        static void FindArea(double length, double width)
        {
            double area = length * width;

            WriteLine("The area is " + area);
        }

        // Method that returns a value.
        static double localTaxRate()
        {
            Write("Enter your local tax rate: ");

            double rate = Convert.ToDouble(ReadLine());

            return rate;
        }
    }
}

