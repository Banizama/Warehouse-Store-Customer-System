using ProgramConsoleMenu;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.ConsoleMenus
{
    class RegisterConsoleMenu : IMenu
    {
        private readonly IOutput _output;
            
        private readonly ConsoleMenu _consoleMenu;

        public RegisterConsoleMenu(IOutput message,      ConsoleMenu consoleMenu)
        {
            _output = message;
                
            _consoleMenu = consoleMenu;
        }

        public IMenu? Show()
        {
            //_output.Clear();

            //bool isSuccess = false;
            //User? user = null;

            //_output.WriteLine("==========| Register Your Account |==========");

            //_output.Write("");

            //Console.ForegroundColor = ConsoleColor.DarkGray;
            //_output.Write("Leave all fields empty if you already have account and want to ");
            //Console.ResetColor();

            //Console.ForegroundColor = ConsoleColor.DarkRed;
            //_output.WriteLine("Log In");
            //Console.ResetColor();


            //while (!isSuccess)
            //{
            //    _output.Write("");

            //    _output.Write("Type your username: ");
            //    string? username = _output.Input();

            //    _output.Write("Type your email: ");
            //    string? email = _output.Input();

            //    _output.Write("Type your password: ");
            //    string? password = _output.Input();
            //    if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(email) && string.IsNullOrEmpty(password))
            //    {
            //        return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.LoginConsoleMenu);
            //    }
            //    else if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            //    {
            //        _output.WriteLine("Please either fill all of the fields or leave all of them empty");
            //    }
            //    else
            //    {
            //        user = _authManager.RegisterUser(username, email, password);
            //        isSuccess = true;
            //    }
            //}
            //if (user != null)
            //{
            //    _consoleMenu.User = user;
            //    return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.UserConsoleMenu);
            //}
            //else
            //{
            //    if (_output is IColoredConsoleOutput coloredConsoleOutput)
            //    {
            //        coloredConsoleOutput.WriteWithColor("Such user already exists", ConsoleColor.DarkRed);
            //        coloredConsoleOutput.WriteWithColor("Press any key to try again", ConsoleColor.DarkRed);
            //    }
            //    Console.ReadKey(true);
                return this;
            //}
        }
    }
}
