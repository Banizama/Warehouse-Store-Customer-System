using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.UsersAction
{
    public class UserActionCreator
    {
        private readonly ItemCreatorManager _itemCreatorManager;
        private readonly WarehouseRepository _warehouseRepository;
        private readonly ItemSQL _item;
        private readonly StoreRepository _storeRepository;
        private readonly IOutput _output;
        private readonly ProgramInputManager _inputManager;
        private readonly UserRepository _userRepository;
        private readonly AuthManager _authManager;

        public UserActionCreator(ItemCreatorManager itemCreatorManager, WarehouseRepository warehouseRepository, ItemSQL item, StoreRepository storeRepository, IOutput output, ProgramInputManager inputManager, UserRepository userRepository, AuthManager authManager)
        {
            _itemCreatorManager = itemCreatorManager;
            _warehouseRepository = warehouseRepository;
            _item = item;
            _storeRepository = storeRepository;
            _output = output;
            _inputManager = inputManager;
            _userRepository = userRepository;
            _authManager = authManager;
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
                IRoleAction adminAction = new AdminAction (_output, _inputManager, _userRepository, _authManager);
                adminAction.RoleAction();
            }
        }

    }
}
