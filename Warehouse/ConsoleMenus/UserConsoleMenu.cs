using System.ComponentModel;
using System.Security.AccessControl;
using WarehouseProgram;
using WarehouseProgram.ConsoleMenus;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace ProgramConsoleMenu
{
    class UserConsoleMenu : IMenu
    {
        //private UserRepository _userRepository;
        private readonly IOutput _output;
        private readonly User _user;
        private readonly ProgramInputManager _inputManager;
        private readonly ConsoleMenu _consoleMenu;
        private readonly StoreRepository _storeRepository;
        private readonly ItemSQL _item;
        private readonly ItemCreatorManager _itemCreatorManager;
        private readonly WarehouseRepository _warehouseRepository;

        public UserConsoleMenu(IOutput output, User user, ProgramInputManager inputManager, ConsoleMenu consoleMenu, StoreRepository storeRepository, ItemSQL item, ItemCreatorManager itemCreatorManager, WarehouseRepository warehouseRepository)
        { 
            _output = output;
            _user = user;
            _inputManager = inputManager;
            _consoleMenu = consoleMenu;
            _storeRepository = storeRepository;
            _item = item;
            _itemCreatorManager = itemCreatorManager;
            _warehouseRepository = warehouseRepository;
        }


        public IMenu? Show()
        {
            _output.Clear();

            _output.WriteLine("==========| Your Personal Menu |==========");
            //_output.Write();
            _output.WriteLine($"Your personal ID: {_user.Id}");
            _output.WriteLine($"Your username: {_user.Username}");
            _output.WriteLine($"Your e-mail: {_user.Email}");
            //_output.Write();
            Store? store = _user.StoreId is int storeId ? _storeRepository.GetStoreByShopId(storeId) : null;
            Warehouse? warehouse = _user.WarehouseId is int warehouseId ? _warehouseRepository.GetWarehouseById(warehouseId) : null;
            if (_user.Role is UserType.WarehouseWorker)
            {
                if (warehouse is Warehouse _warahouse)
                    _output.WriteLine($"Your warehouse is: {_warahouse.WarehouseName}");
                else _output.WriteLine("You don`t have a linked warehouse");

                bool bigFlag = true;

                while (bigFlag)
                {
                    int actionOptionIndex = _inputManager.ArrowControls("==========| Choose wanted action |==========", ["Create Items", "q"]);

                    if (actionOptionIndex == 0)
                    {
                        bool flag = true;
                        while (flag)
                        {
                            int optionIndex = _inputManager.ArrowControls("==========| Choose item type |==========", ["Food", "Electronic", "Furniture", "Go Back"]);

                            switch (optionIndex)
                            {
                                case 0:
                                    _itemCreatorManager.ReadFoodItemData();
                                    break;
                                case 1:
                                    _itemCreatorManager.ReadElectronicItemData();
                                    break;
                                case 2:
                                    _itemCreatorManager.ReadFurnitureItemData();
                                    break;
                                case 3:
                                    flag = false;
                                    break;
                            }
                            //return null; 
                        }
                    }
                }
            }
            else if (_user.Role == UserType.StoreWorker)
                if (store is Store userStore)
                    _output.WriteLine($"Your shop is: {userStore.StoreName}");
                else _output.WriteLine("You don`t have a linked store");
            return null;
        }
    }
}