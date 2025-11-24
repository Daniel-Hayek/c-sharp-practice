using System;
using System.Security.Cryptography.X509Certificates;
namespace HelloWorldApp;

static class HelloWorldProgram {
    static void Main(string[] args){
        Console.WriteLine("Welcome to your task tracker!");
        Console.WriteLine("Your options: ");
        Console.WriteLine("1: View all tasks");
        Console.WriteLine("2: Exit");

        string x = "Test";
        int y = 1;
        int z = 2;

        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine(x);
        Console.WriteLine($"Hello, {x}");
        Console.WriteLine(y + z);

        Console.ResetColor();

        string? input = Console.ReadLine();

        Console.WriteLine($"You wrote {input}");
    }
}