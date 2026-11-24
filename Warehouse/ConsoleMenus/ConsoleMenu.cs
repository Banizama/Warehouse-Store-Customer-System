using ProgramConsoleMenu;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;
using WarehouseProgram.UsersAction;

namespace WarehouseProgram.ConsoleMenus
{
    /// <summary>
    /// Base class of all console menus
    /// </summary>
    public class ConsoleMenu
    {
        private readonly IOutput _output;
        private readonly AuthManager _authManager;
        private readonly UserRepository _userRepository;
        private readonly ProgramInputManager _inputManager;
        private readonly StoreRepository _storeRepository;
        private readonly ItemSQL _itemSQL;
        private readonly ItemCreatorManager _itemCreatorManager;
        private readonly WarehouseRepository _warehouseRepository;
        private readonly UserActionCreator _actionCreator;

        public ConsoleMenu(IOutput output, AuthManager authManager, UserRepository userRepository, ProgramInputManager inputManager, StoreRepository storeRepository, ItemSQL itemSQL, ItemCreatorManager itemCreatorManager, WarehouseRepository warehouseRepository, UserActionCreator actionCreator)
        {
            _output = output;
            _authManager = authManager;
            _userRepository = userRepository;
            _inputManager = inputManager;
            _storeRepository = storeRepository;
            _itemSQL = itemSQL;
            _itemCreatorManager = itemCreatorManager;
            _warehouseRepository = warehouseRepository;
            _actionCreator = actionCreator;
        }

        //private readonly IColoredConsoleOutput _coloredConsoleOutput;

        /// <summary>
        /// Gets or sets the user associated with the current context.
        /// </summary
        public User? User { get; set; }

        /// <summary>
        /// Initializes new instance of ConsoleMenu with given values
        /// </summary>
        /// <param name="manager">The manager responsible for output rendering</param>
        /// <param name="authManager">The authManager responsible for authentication</param>
        /// <param name="userRepository">The userRepository responsible for quering user table data</param>
        /// <param name="inputManager">The inputManager responsible for input</param>
        /// <param name="storeRepository">The storeRepository responsible for quering store table data</param>
       
        /// <summary>
        /// Initializes new instance of a console menu by given menu type
        /// </summary>
        /// <param name="menusType">The type of the menu to create</param>
        /// <returns>Returns a console menu</returns>
        public IMenu? CreateConsoleMenu(ConsoleMenusType menusType) // simple factory method
        {
            switch (menusType)
            {
                case ConsoleMenusType.LoginConsoleMenu:
                    return new LoginConsoleMenu(_output, _authManager, this);
                case ConsoleMenusType.RegisterConsoleMenu:
                    return new RegisterConsoleMenu(_output, _authManager, this);
                case ConsoleMenusType.SettingsConsoleMenu:
                    if (User is null) return new LoginConsoleMenu(_output, _authManager, this);
                    return new SettingsConsoleMenu(User, _output, _userRepository, _inputManager, this);
                case ConsoleMenusType.StartConsoleMenu:
                    return new StartConsoleMenu(_output, _authManager, _inputManager, this);
                case ConsoleMenusType.UserConsoleMenu:
                    if (User is  null) return new LoginConsoleMenu(_output, _authManager, this);
                    return new UserConsoleMenu(_output, User, _inputManager, this, _actionCreator);
                default:
                    return null;
            }
        }
    }
}

