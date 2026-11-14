using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public interface IMessage
{
    public void Print(string message);

    public void PrintAndStay(string message);
    public void Print();

    public void Clear();

    public string? Input();

}

namespace Warehouse.ProgramManagers
{
    public class OIManager : IMessage
    {
        //List<string> optionsList = new();
        //int optionIndex = 0;

        public void Print(string message)
        {
            Console.WriteLine(message);
        }
        public void PrintAndStay(string message)
        {
            Console.Write(message);
        }

        public void Print()
        {
            Console.WriteLine();
        }

        public void Clear()
        {
            Console.Clear();
        }

        public string? Input()
        {
            return Console.ReadLine();
        }

        
    }
}