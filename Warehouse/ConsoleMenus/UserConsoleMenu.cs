using WarehouseProgram.ConsoleMenus;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.UsersAction;
using WarehouseProgram.Enums;
using WarehouseProgram.ProgramEntities.Users;

namespace ProgramConsoleMenu
{
    class UserConsoleMenu : IMenu
    {
        //private UserRepository _userRepository;
        private readonly IOutput _output;
        private User? _currentUser;
        private readonly ProgramInputManager _inputManager;
        private readonly ConsoleMenu _consoleMenu;
        private readonly UserActionCreator _actionCreator;

        public UserConsoleMenu(IOutput output, User currentUser, ProgramInputManager inputManager, ConsoleMenu consoleMenu, UserActionCreator actionCreator)
        {
            _output = output;
            _currentUser = currentUser;
            _inputManager = inputManager;
            _consoleMenu = consoleMenu;
            _actionCreator = actionCreator;
        }

        public IMenu? Show()
        {
            _output.Clear();

            _output.WriteLine("==========| Your Personal Menu |==========");
            //_output.Write();
            _output.WriteLine($"Your personal ID: {_currentUser.Id}");
            _output.WriteLine($"Your username: {_currentUser.Username}");
            _output.WriteLine($"Your e-mail: {_currentUser.Email}");
            _output.WriteLine("Press any key to proceed");
            Console.ReadKey(true);

            while (true)
            {
                int optionIndex = _inputManager.ArrowControls("==========| Choose desirable action |==========", [$"{_currentUser.Role} actions", "Log Out"]);
                switch (optionIndex)
                {
                    case 0:
                        _actionCreator.CreateUserAction(_currentUser);
                        break;
                    case 1:
                        return LogOut();
                    default:
                        _output.WriteLine("Invalid action");
                        break;
                }
            }
        }

        public IMenu? LogOut()
        {
            _currentUser = null;
            return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.LoginConsoleMenu);

        }
    }
}