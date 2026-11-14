using ProgramConsoleMenu;
using Warehouse.Interfaces;
using Warehouse.ProgramEntities;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;

namespace Warehouse.ConsoleMenus
{
    class RegisterConsoleMenu : IMenu
    {
        private readonly IMessage _message;
        private readonly AuthManager _authManager;
        private readonly ConsoleMenu _consoleMenu;

        public RegisterConsoleMenu(IMessage message, AuthManager authManager, ConsoleMenu consoleMenu)
        {
            _message = message;
            _authManager = authManager;
            _consoleMenu = consoleMenu;
        }

        public IMenu? Show()
        {
            _message.Clear();

            bool isSuccess = false;
            User? user = null;

            _message.Print("==========| Register Your Account |==========");

            _message.Print();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            _message.PrintAndStay("Leave all fields empty if you already have account and want to ");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.DarkRed;
            _message.Print("Log In");
            Console.ResetColor();


            while (!isSuccess)
            {
                _message.Print();

                _message.PrintAndStay("Type your username: ");
                string? username = _message.Input();

                _message.PrintAndStay("Type your email: ");
                string? email = _message.Input();

                _message.PrintAndStay("Type your password: ");
                string? password = _message.Input();
                if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(email) && string.IsNullOrEmpty(password))
                {
                    return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.LoginConsoleMenu);
                }
                else if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    _message.Print("Please either fill all of the fields or leave all of them empty");
                }
                else
                {
                    user = _authManager.RegisterUser(username, email, password);
                    isSuccess = true;
                }
            }
            if (user != null)
            {
                _consoleMenu.User = user;
                return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.UserConsoleMenu);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                _message.Print("Such user already exists");
                _message.Print("Press any key to try again");
                Console.ResetColor();
                Console.ReadKey(true);
                return this;
            }
        }
    }
}
