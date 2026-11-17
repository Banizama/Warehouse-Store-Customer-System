namespace Warehouse.Interfaces
{
    public interface IColoredConsoleOutput : IOutput
    {
        public void WriteBadText(string text);
    }
}
