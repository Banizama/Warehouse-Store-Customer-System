using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.UsersAction
{
    public class UserActionCreator
    {
        private readonly ItemManager _itemCreatorManager;
        private readonly WarehouseRepository _warehouseRepository;
        private readonly ItemSQL _item;
        private readonly StoreRepository _storeRepository;
        private readonly IOutput _output;
        private readonly ProgramInputManager _inputManager;
        private readonly UserRepository _userRepository;
            
       


        public UserActionCreator(ItemManager itemCreatorManager, WarehouseRepository warehouseRepository, ItemSQL item, StoreRepository storeRepository, IOutput output, ProgramInputManager inputManager, UserRepository userRepository)
        {
            _itemCreatorManager = itemCreatorManager;
            _warehouseRepository = warehouseRepository;
            _item = item;
            _storeRepository = storeRepository;
            _output = output;
            _inputManager = inputManager;
            _userRepository = userRepository;
                
        }

        public void CreateUserAction(User user)
        {
            if (user.Role == UserType.WarehouseWorker)
            {
               IRoleAction warehouseWorkerAction = new WarehouseWorkerAction (_itemCreatorManager, _warehouseRepository, user, _output, _inputManager);
               warehouseWorkerAction.RoleAction();
            }
            else if (user.Role == UserType.Admin)
            {
                IRoleAction adminAction = new AdminAction (_output, _inputManager, _userRepository);
                adminAction.RoleAction();
            }
            else if (user.Role == UserType.StoreWorker)
            {
                IRoleAction storeWorkerAction = new StoreWorkerAction(_itemCreatorManager, _storeRepository, user, _output, _inputManager, _item);
                storeWorkerAction.RoleAction();
            }
        }

    }
}
