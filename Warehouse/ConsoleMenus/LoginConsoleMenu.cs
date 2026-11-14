using Microsoft.Win32;
using ProgramConsoleMenu;
using Warehouse.Interfaces;
using Warehouse.ProgramEntities;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;


namespace Warehouse.ConsoleMenus
{
    class LoginConsoleMenu : IMenu
    {
        private readonly IMessage _manager;
        private readonly AuthManager _authManager;
        private readonly ConsoleMenu _consoleMenu;

        public LoginConsoleMenu(IMessage manager, AuthManager authManager, ConsoleMenu consoleMenu)
        { 
            _manager = manager;
            _authManager = authManager;
            _consoleMenu = consoleMenu;
        }

        public IMenu? Show()
        {
            _manager.Clear();

            _manager.Print("==========| Log In Your Account |==========");

            _manager.Print();
            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            _manager.PrintAndStay("Leave all fields empty if you do not have an account and want to "); 
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.DarkRed;
            _manager.Print("Register");
            Console.ResetColor();
            
            bool isSuccess = false;
            User? user = null;
            while (!isSuccess)
            {
                _manager.Print();

                _manager.PrintAndStay("Type your username: ");
                string? username = Console.ReadLine();

                _manager.PrintAndStay("Type your password: ");
                string? password = Console.ReadLine();

                if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
                {
                    return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.RegisterConsoleMenu);
                }
                else if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    _manager.Print("Please either fill all of the fields or leave all of them empty");
                }
                else
                {
                    user = _authManager.VerifyUser(username, password);
                    if (user == null)
                    {
                        _manager.Print("Such user has not been found");
                    }
                    else
                    {
                        isSuccess = true;
                    }
                }
            }
            if (user != null)
            {
                _manager.Clear();
                _consoleMenu.User = user;
                return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.UserConsoleMenu);
            }
            return this;
        }

    }
}
