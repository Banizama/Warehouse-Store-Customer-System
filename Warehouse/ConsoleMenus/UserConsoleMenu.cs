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
        private readonly IMessage _message;
        private readonly User _user;
        private readonly ProgramInputManager _inputManager;
        private readonly ConsoleMenu _consoleMenu;
        private readonly StoreRepository _storeRepository;
        private readonly ItemSQL _item;

        public UserConsoleMenu(IMessage message, User user, ProgramInputManager inputManager, ConsoleMenu consoleMenu, StoreRepository storeRepository, ItemSQL item)
        { 
            _message = message;
            _user = user;
            _inputManager = inputManager;
            _consoleMenu = consoleMenu;
            _storeRepository = storeRepository;
            _item = item;
        }


        public IMenu? Show()
        {
            _message.Clear();

            _message.Print("==========| Your Personal Menu |==========");
            _message.Print();
            _message.Print($"Your personal ID: {_user.Id}");
            _message.Print($"Your username: {_user.Username}");
            _message.Print($"Your e-mail: {_user.Email}");
            _message.Print();
            Store? store = _user.StoreId is int storeId ? _storeRepository.GetStoreByShopId(storeId) : null;
            if (_user.Role == "Worker")
            {
                if (store is Store userStore)
                    _message.Print($"Your shop is: {userStore.StoreName}");
                else _message.Print("You don`t have a linked store");


                string title = _inputManager.StringValueInput("title");

                string description = _inputManager.StringValueInput("description");
                
                decimal price = _inputManager.DecimalValueInput("price");
                
                int warehouseId = _inputManager.IntValueInput("warehouse ID");
                
                int waranty = _inputManager.IntValueInput("warenty");

                ElectronicItem item = new ElectronicItem(title, description, price, warehouseId, waranty);

                _item.InsertElectronicItem(item);
            }

            //_inputManager.ArrowControls("")
            return null;
        }
    }
}