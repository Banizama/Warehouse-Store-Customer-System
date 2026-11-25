using System.Drawing;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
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
                        int deleteOptionIndex = _inputManager.ArrowControls("==========| Choose desirable action |==========", ["Delete Item", "Go Back"]);
                        switch (deleteOptionIndex)
                        {
                            
                            case 0:
                                int itemId = _inputManager.IntValueInput("Type item id: ");

                                bool isDeleted = _itemManager.DeleteItemFromDB(itemId);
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
                                break;
                            case 1:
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
