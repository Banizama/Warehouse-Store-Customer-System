using System.Runtime.CompilerServices;

namespace Warehouse.ProgramManagers
{
     public class ProgramInputManager
    {
        private readonly IMessage _message;

        public ProgramInputManager(IMessage message)
        {
            _message = message;
        }

        public int IntValueInput(string valueName)
        {
            while (true)
            {
                _message.PrintAndStay($"Type {valueName} value: ");
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    return (result);
                }
                else _message.Print($"Invalid {valueName} value, pleae try again");
            }
        }

        public string StringValueInput(string valueName)
        {
            while (true)
            {
                _message.PrintAndStay($"Type {valueName} value: ");
                string result = Console.ReadLine();
                if (!string.IsNullOrEmpty(result))
                {
                    return result;
                }
                else _message.Print($"Invalid {valueName} value, pleae try again");
            }
        }

        public decimal DecimalValueInput(string valueName)
        {
            while (true)
            {
                _message.PrintAndStay($"Type {valueName} value: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal result))
                {
                    return (result);
                }
                else _message.Print($"Invalid {valueName} value, pleae try again");
            }
        }

        public void PrintOptionList(string[] optionsArray, int optionIndex)
        {
            for (int i = 0; i < optionsArray.Length; i++)
            {
                if (optionIndex == i)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    _message.Print($">{optionsArray[i]}<");
                    Console.ResetColor();
                }
                else
                {
                    _message.Print($"{optionsArray[i]}");
                }
            }
        }

        public int ArrowControls(string menuMessage, string[] optionsArray)
        {
            int optionIndex = 0;
            ConsoleKey pressedKey = ConsoleKey.None;
                do
                {
                    _message.Clear();
                    _message.Print(menuMessage);
                    _message.Print();
                    _message.Print("Choose using arrow-up and arrow-down");

                    PrintOptionList(optionsArray, optionIndex);

                    ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
                    pressedKey = consoleKeyInfo.Key;

                    if (pressedKey == ConsoleKey.UpArrow)
                    {
                        optionIndex--;
                        if (optionIndex < 0) optionIndex = optionsArray.Length - 1;
                        //_message.Print($"{pressedKey} {optionIndex}");
                    }
                    else if (pressedKey == ConsoleKey.DownArrow)
                    {
                        optionIndex++;
                        if (optionIndex >= optionsArray.Length) optionIndex = 0;
                        //_message.Print($"{pressedKey} {optionIndex}");
                    }

                } while (pressedKey != ConsoleKey.Enter);
            //_message.Print($"{pressedKey} {optionIndex}");
            _message.Clear();
            return optionIndex;
        }
    }
}
