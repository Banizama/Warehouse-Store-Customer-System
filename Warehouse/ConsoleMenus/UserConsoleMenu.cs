using System.Security.AccessControl;
using Warehouse;
using Warehouse.ConsoleMenus;
using Warehouse.Interfaces;
using Warehouse.ProgramEntities;
using Warehouse.ProgramEntities.Items;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;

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

        public UserConsoleMenu(IOutput output, User user, ProgramInputManager inputManager, ConsoleMenu consoleMenu, StoreRepository storeRepository, ItemSQL item, ItemCreatorManager itemCreatorManager)
        { 
            _output = output;
            _user = user;
            _inputManager = inputManager;
            _consoleMenu = consoleMenu;
            _storeRepository = storeRepository;
            _item = item;
            _itemCreatorManager = itemCreatorManager;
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
            if (_user.Role == "Worker")
            {
                if (store is Store userStore)
                    _output.WriteLine($"Your shop is: {userStore.StoreName}");
                else _output.WriteLine("You don`t have a linked store");

                int optionIndex = _inputManager.ArrowControls("====| Choose item type |====", ["Food", "Electronic", "Furniture"]);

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
                    }
                return null;


                
            }

            //_inputManager.ArrowControls("")
            return null;
        }
    }
}