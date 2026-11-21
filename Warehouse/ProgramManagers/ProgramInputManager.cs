using System.Globalization;
using System.Runtime.CompilerServices;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;

namespace WarehouseProgram.ProgramManagers
{
     public class ProgramInputManager
    {
        private readonly IOutput _output;

        public ProgramInputManager(IOutput output)
        {
            _output = output;
        }

        public int IntValueInput(string outputMessage = "")
        {
            while (true)
            {
                _output.Write($"{outputMessage}");
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int result))
                {
                    return result;
                }
                else if (input == "") return -1;
                else _output.WriteLine($"Invalid value, pleae try again");
            }
        }
        
        public DateTime DateTimeValueInput(string outputMessage)
        {
            while (true)
            {
                _output.Write($"{outputMessage}");

                string[] formats = { "yyyy-MM-dd", "dd.MM.yyyy", "dd/MM/yyyy" };

                if (DateTime.TryParseExact(Console.ReadLine(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                else _output.Write($"Invalid value, please try again");
            }
        }

        public string StringValueInput(string outputMessage)
        {
            while (true)
            {
                _output.WriteLine($"{outputMessage}");
                string? result = Console.ReadLine();
                if (!string.IsNullOrEmpty(result))
                {
                    return result;
                }
                else _output.Write($"Invalid value, pleae try again");
            }
        }

        public decimal DecimalValueInput(string outputMessage)
        {
            while (true)
            {
                _output.WriteLine($"{outputMessage}");
                if (decimal.TryParse(Console.ReadLine(), out decimal result))
                {
                    return result;
                }
                else _output.Write($"Invalid value, pleae try again");
            }
        }

        public void WriteOptionList(string[] optionsArray, int optionIndex)
        {
            for (int i = 0; i < optionsArray.Length; i++)
            {
                if (optionIndex == i)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    _output.WriteLine($">{optionsArray[i]}<");
                    Console.ResetColor();
                }
                else
                {
                    _output.WriteLine($"{optionsArray[i]}");
                }
            }
        }

        //private static void MapAction<TEnum>(int optionIndex, out StoreWorkerActionType result) => result = optionIndex switch
        //{
        //    0 => StoreWorkerActionType.CreateItems,
        //    _ => throw new ArgumentException("Invalid action type!")
        //};

        //private static void MapAction<TEnum>(int optionIndex, out ItemCreationActionType result) => result = optionIndex switch
        //{
        //    0 => ItemCreationActionType.CreateFoodItem,
        //    1 => ItemCreationActionType.CreateElectricItem,
        //    2 => ItemCreationActionType.CreateFurnitureItem,
        //    3 => ItemCreationActionType.Exit,
        //    _ => throw new ArgumentException("Invalid action type!")
        //};


        public int ArrowControls(string menuMessage, string[] optionsArray)
        {
            int optionIndex = 0;
            ConsoleKey pressedKey = ConsoleKey.None;
                do
                {
                    _output.Clear();
                    _output.WriteLine(menuMessage);
                    _output.Write("");
                    _output.WriteLine("Choose using arrow-up and arrow-down");

                    WriteOptionList(optionsArray, optionIndex);

                    ConsoleKeyInfo consoleKeyInfo = Console.ReadKey(true);
                    pressedKey = consoleKeyInfo.Key;

                    if (pressedKey == ConsoleKey.UpArrow)
                    {
                        optionIndex--;
                        if (optionIndex < 0) optionIndex = optionsArray.Length - 1;
                        //_message.Write($"{pressedKey} {optionIndex}");
                    }
                    else if (pressedKey == ConsoleKey.DownArrow)
                    {
                        optionIndex++;
                        if (optionIndex >= optionsArray.Length) optionIndex = 0;
                        //_message.Write($"{pressedKey} {optionIndex}");
                    }

                } while (pressedKey != ConsoleKey.Enter);
            //_message.Write($"{pressedKey} {optionIndex}");
            _output.Clear();

            return optionIndex;
        }
    }
}
