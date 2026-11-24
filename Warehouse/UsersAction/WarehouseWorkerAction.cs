using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.UsersAction
{
    public  class WarehouseWorkerAction : IRoleAction
    {
        private readonly ItemCreatorManager _itemCreatorManager;
        private readonly WarehouseRepository _warehouseRepository;
        private readonly User _user;
        private readonly IOutput _output;
        private readonly ProgramInputManager _inputManager;

        public WarehouseWorkerAction(ItemCreatorManager itemCreatorManager, WarehouseRepository warehouseRepository, User user, IOutput output, ProgramInputManager inputManager)
        {
            _itemCreatorManager = itemCreatorManager;
            _warehouseRepository = warehouseRepository;
            _user = user;
            _output = output;
            _inputManager = inputManager;
        }

        public void RoleAction()
        {
            Warehouse? warehouse = _user.WarehouseId is int warehouseId ? _warehouseRepository.GetWarehouseById(warehouseId) : null;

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
    }
}
