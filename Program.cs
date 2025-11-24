using System;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
namespace HelloWorldApp;

static class HelloWorldProgram {

    static void Main(string[] args){
        List<string> tasks = [];


        Console.WriteLine("Welcome to your task tracker!");
        Console.WriteLine("Your options: ");
        Console.WriteLine("1: View all tasks");
        Console.WriteLine("2: Exit");
        Console.Write("Your input: ");

        // string x = "Test";
        // int y = 1;
        // int z = 2;

        // Console.ForegroundColor = ConsoleColor.Green;

        // Console.WriteLine(x);
        // Console.WriteLine($"Hello, {x}");
        // Console.WriteLine(y + z);

        // Console.ResetColor();

        string? input = Console.ReadLine();
        int option = int.Parse(input!);

        if (int.Parse(input!) > 2 || int.Parse(input!) < 1)
        {
            Console.WriteLine("That's not a valid number.");
        }

        while(option != 2)
        {
            if (int.Parse(input!) == 1)
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("No tasks yet.");
                } else
                {
                    Console.WriteLine("Your tasks: ");

                    foreach(string t in tasks)
                    {
                        Console.WriteLine(t);
                    }
                }

            }

            Console.Write("Your input: ");
            input = Console.ReadLine();
            option = int.Parse(input!);

            if (int.Parse(input!) > 2 || int.Parse(input!) < 1)
            {
                Console.WriteLine("That's not a valid number.");
            }
        }
        Console.WriteLine("Goodbye.");
    }
}