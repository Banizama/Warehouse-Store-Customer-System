using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseProgram.Interfaces;




namespace WarehouseProgram.ProgramManagers
{
    public class ConsoleOutputManager : IColoredConsoleOutput
    {
        //List<string> optionsList = new();
        //int optionIndex = 0

        public void Clear()
        {
            Console.Clear();
        }

        public string? Input()
        {
            return Console.ReadLine();
        }

        public void WriteLineWithColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine($"{text}");
            Console.ResetColor();
        }

        public void WriteWithColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write($"{text}");
            Console.ResetColor();
        }

        public void WriteLine(string message)
        {
            Console.WriteLine(message);
        }

        public void Write(string message)
        {
            Console.Write(message);
        }
    }
}