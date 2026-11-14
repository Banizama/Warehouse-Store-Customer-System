using ProgramConsoleMenu;
using Warehouse.Interfaces;
using Warehouse.ProgramEntities;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;

namespace Warehouse.ConsoleMenus
{
    /// <summary>
    /// Base class of all console menus
    /// </summary>
    public class ConsoleMenu
    {
        private readonly IMessage _manager;
        private readonly AuthManager _authManager;
        private readonly UserRepository _userRepository;
        private readonly ProgramInputManager _inputManager;
        private readonly StoreRepository _storeRepository;
        private readonly ItemSQL _itemSQL;

        /// <summary>
        /// Gets or sets the user associated with the current context.
        /// </summary>
        public User? User { get; set; }

        /// <summary>
        /// Initializes new instance of ConsoleMenu with given values
        /// </summary>
        /// <param name="manager">The manager responsible for output rendering</param>
        /// <param name="authManager">The authManager responsible for authentication</param>
        /// <param name="userRepository">The userRepository responsible for quering user table data</param>
        /// <param name="inputManager">The inputManager responsible for input</param>
        /// <param name="storeRepository">The storeRepository responsible for quering store table data</param>
        public ConsoleMenu(IMessage manager, AuthManager authManager, UserRepository userRepository, ProgramInputManager inputManager, StoreRepository storeRepository, ItemSQL itemSQL)
        {
            _manager = manager;
            _authManager = authManager;
            _userRepository = userRepository;
            _inputManager = inputManager;
            _storeRepository = storeRepository;
            _itemSQL = itemSQL;
        }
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
                    return new LoginConsoleMenu(_manager, _authManager, this);
                case ConsoleMenusType.RegisterConsoleMenu:
                    return new RegisterConsoleMenu(_manager, _authManager, this);
                case ConsoleMenusType.SettingsConsoleMenu:
                    if (User == null) return new LoginConsoleMenu(_manager, _authManager, this);
                    return new SettingsConsoleMenu(User, _manager, _userRepository, _inputManager, this);
                case ConsoleMenusType.StartConsoleMenu:
                    return new StartConsoleMenu(_manager, _authManager, _inputManager, this);
                case ConsoleMenusType.UserConsoleMenu:
                    if (User == null) return new LoginConsoleMenu(_manager, _authManager, this);
                    return new UserConsoleMenu(_manager, User, _inputManager, this, _storeRepository, _itemSQL);
                default:
                    return null;
            }
        }
    }
}

