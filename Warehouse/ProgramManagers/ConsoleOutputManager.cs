using System;
using System.Collections.Generic;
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

        public void WriteBadText(string text)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.Write($"{text,-20}");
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