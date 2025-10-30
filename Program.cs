// See https://aka.ms/new-console-template for more information
using System;

namespace MyFirstProject
{
    internal class Program
    {
        static int d = 6;
        int y = 5;
        public Program(int a)
        {
            y = a;
        }
        static void Main(String []args)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Program obj = new Program(300);
            Console.WriteLine($"{d}");
            Console.WriteLine($"{obj.y}");
           
        }
    }
}
