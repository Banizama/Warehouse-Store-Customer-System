using System.Drawing;

namespace WarehouseProgram.Interfaces
{
    public interface IColoredConsoleOutput : IOutput
    {
        public void WriteLineWithColor(string text, ConsoleColor color);

        public void WriteWithColor(string text, ConsoleColor color);
    }
}
