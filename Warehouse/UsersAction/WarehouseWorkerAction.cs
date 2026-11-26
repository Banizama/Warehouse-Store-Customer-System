using System.Drawing;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.UsersAction
{
    public  class WarehouseWorkerAction : IRoleAction
    {
        private readonly ItemManager _itemManager;
        private readonly WarehouseRepository _warehouseRepository;
        private readonly User _user;
        private readonly IOutput _output;
        private readonly ProgramInputManager _inputManager;

        public WarehouseWorkerAction(ItemManager itemCreatorManager, WarehouseRepository warehouseRepository, User user, IOutput output, ProgramInputManager inputManager)
        {
            _itemManager = itemCreatorManager;
            _warehouseRepository = warehouseRepository;
            _user = user;
            _output = output;
            _inputManager = inputManager;
        }

        public void IsDeletedItemOutput(bool isDeleted, ref bool deleteFlag)
        {
            if (_output is IColoredConsoleOutput output)
            {
                if (isDeleted)
                {
                    output.WriteLineWithColor("Item's been deleted successfully", ConsoleColor.DarkGreen);
                    output.WriteLineWithColor("Press any key to proceed", ConsoleColor.DarkGreen);
                    Console.ReadKey(true);
                    deleteFlag = false;
                }
                else
                {
                    output.WriteLineWithColor("Something went wrong, item was not deleted", ConsoleColor.DarkRed);
                    output.WriteLineWithColor("Press any key to proceed", ConsoleColor.DarkRed);
                    Console.ReadKey(true);
                    deleteFlag = false;
                }
            }
        }

        private void DeleteFoodWindow(ref bool deleteFlag)
        {
            _output.WriteLine("====| Delete Food Item |====");
            int itemId = _inputManager.IntValueInput("Type item id: ");

            Item? item = _itemManager.GetItemById(itemId, ItemType.Food);

            if (item is not null && _output is IColoredConsoleOutput coloredOutput)
            {
                coloredOutput.WriteLineWithColor(item.ToString(), ConsoleColor.DarkBlue);
                _output.WriteLine("Press any key to delete this item from database");
                Console.ReadKey(true);

                bool isDeleted = _itemManager.DeleteItemFromDB(itemId);

                IsDeletedItemOutput(isDeleted, ref deleteFlag);
            }
            else
            {
                if (_output is IColoredConsoleOutput colored)
                {
                    colored.WriteLineWithColor("No item was found with such id", ConsoleColor.DarkRed);
                    colored.WriteLineWithColor("Press any key to proceed", ConsoleColor.DarkRed);
                    Console.ReadKey(true);
                }
            }
        }

        private void DeleteElectronicWindow(ref bool deleteFlag)
        {
            _output.WriteLine("====| Delete Electronic Item |====");
            int electronicItemId = _inputManager.IntValueInput("Type item id: ");

            Item? electronicItem = _itemManager.GetItemById(electronicItemId, ItemType.Electronic);

            if (electronicItem is not null && _output is IColoredConsoleOutput coloredOutput)
            {
                coloredOutput.WriteLineWithColor(electronicItem.ToString(), ConsoleColor.DarkBlue);
                _output.WriteLine("Press any key to delete this item from database");
                Console.ReadKey(true);

                bool isDeleted = _itemManager.DeleteItemFromDB(electronicItemId);

                IsDeletedItemOutput(isDeleted, ref deleteFlag);
            }
            else
            {
                if (_output is IColoredConsoleOutput colored)
                {
                    colored.WriteLineWithColor("No item was found with such id", ConsoleColor.DarkRed);
                    colored.WriteLineWithColor("Press any key to proceed", ConsoleColor.DarkRed);
                    Console.ReadKey(true);
                }
            }
        }

        private void DeleteFurnitureWindow(ref bool deleteFlag)
        {
            _output.WriteLine("====| Delete Furniture Item |====");
            int furnitureItemId = _inputManager.IntValueInput("Type item id: ");

            Item? furnitureItem = _itemManager.GetItemById(furnitureItemId, ItemType.Furniture);

            if (furnitureItem is not null && _output is IColoredConsoleOutput coloredOutput)
            {
                coloredOutput.WriteLineWithColor(furnitureItem.ToString(), ConsoleColor.DarkBlue);
                _output.WriteLine("Press any key to delete this item from database");
                Console.ReadKey(true);

                bool isDeleted = _itemManager.DeleteItemFromDB(furnitureItemId);

                IsDeletedItemOutput(isDeleted, ref deleteFlag);
            }
            else
            {
                if (_output is IColoredConsoleOutput colored)
                {
                    colored.WriteLineWithColor("No item was found with such id", ConsoleColor.DarkRed);
                    colored.WriteLineWithColor("Press any key to proceed", ConsoleColor.DarkRed);
                    Console.ReadKey(true);
                }
            }
        }

        

        public void RoleAction()
        {
            Warehouse? warehouse = _user.WarehouseId is int warehouseId ? _warehouseRepository.GetWarehouseById(warehouseId) : null;
            
            bool flag = true;

            while (flag)
            {
                int actionOptionIndex = _inputManager.ArrowControls("==========| Choose wanted action |==========", ["Create Item", "Delete Item", "Go Back"]);

                if (actionOptionIndex == 0)
                {
                    bool CreateFlag = true;
                    while (CreateFlag)
                    {
                        int createOptionIndex = _inputManager.ArrowControls("==========| Choose item type you want to create|==========", ["Food", "Electronic", "Furniture", "Go Back"]);

                        switch (createOptionIndex)
                        {
                            case 0:
                                _itemManager.ReadFoodItemDataAndInsertIntoDB();
                                break;
                            case 1:
                                _itemManager.ReadElectronicItemDataAndInsertIntoDB();
                                break;
                            case 2:
                                _itemManager.ReadFurnitureItemDataAndInsertIntoDB();
                                break;
                            case 3:
                                CreateFlag = false;
                                break;
                        }
                        //return null; 
                    }
                }
                else if (actionOptionIndex == 1)
                {
                    bool deleteFlag = true;
                    while (deleteFlag)
                    {
                        int deleteOptionIndex = _inputManager.ArrowControls("==========| Choose desirable action |==========", ["Delete Food Item", "Delete Electronic Item", "Delete Furniture Item", "Go Back"]);
                        switch (deleteOptionIndex)
                        {
                            
                            case 0:
                                DeleteFoodWindow(ref deleteFlag);
                                break;
                            case 1:
                                DeleteElectronicWindow(ref deleteFlag);
                                break;
                            case 2:
                                DeleteFurnitureWindow(ref deleteFlag);
                                break;
                            case 3:
                                deleteFlag = false;
                                break;
                        }
                    }
                }
                else flag = false;

            }
        }
    }
}
