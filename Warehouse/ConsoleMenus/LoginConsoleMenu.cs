using Microsoft.Win32;
using ProgramConsoleMenu;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;


namespace WarehouseProgram.ConsoleMenus
{
    class LoginConsoleMenu : IMenu
    {
        private readonly IOutput _output;
        private readonly AuthManager _authManager;
        private readonly ConsoleMenu _consoleMenu;

        public LoginConsoleMenu(IOutput manager, AuthManager authManager, ConsoleMenu consoleMenu)
        { 
            _output = manager;
            _authManager = authManager;
            _consoleMenu = consoleMenu;
        }

        public IMenu? Show()
        {
            _output.Clear();

            _output.WriteLine("==========| Log In Your Account |==========");

            _output.Write("");
            
            Console.ForegroundColor = ConsoleColor.DarkGray;
            _output.Write("Leave all fields empty if you do not have an account and want to "); 
            Console.ResetColor();
            
            Console.ForegroundColor = ConsoleColor.DarkRed;
            _output.WriteLine("Register");
            Console.ResetColor();
            
            bool isSuccess = false;
            User? user = null;
            while (!isSuccess)
            {
                _output.Write("");

                _output.Write("Type your username: ");
                string? username = Console.ReadLine();

                _output.Write("Type your password: ");
                string? password = Console.ReadLine();

                if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
                {
                    return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.RegisterConsoleMenu);
                }
                else if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    _output.WriteLine("Please either fill all of the fields or leave all of them empty");
                }
                else
                {
                    user = _authManager.VerifyUser(username, password);
                    if (user == null)
                    {
                        _output.WriteLine("Such user has not been found");
                    }
                    else
                    {
                        isSuccess = true;
                    }
                }
            }
            if (user != null)
            {
                _output.Clear();
                _consoleMenu.User = user;
                return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.UserConsoleMenu);
            }
            return this;
        }

    }
}
