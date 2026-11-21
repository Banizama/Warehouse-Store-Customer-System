

using System.Xml.Serialization;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramManagers;

namespace WarehouseProgram.ConsoleMenus
{
    class StartConsoleMenu : IMenu
    {
        private readonly IOutput _message;
        private readonly AuthManager _authManager;
        private readonly ProgramInputManager _inputManager;
        private readonly ConsoleMenu _consoleMenu;

        public StartConsoleMenu(IOutput message, AuthManager authManager, ProgramInputManager inputManager, ConsoleMenu consoleMenu)
        {
            _message = message;
            _authManager = authManager;
            _inputManager = inputManager;
            _consoleMenu = consoleMenu;
        }

        public IMenu? Show()
        {
            //ConsoleKey? consoleKey

            int optionIndex = _inputManager.ArrowControls("==========| Main menu |==========", ["Register your account", "Log In", "Exit"]);

            switch (optionIndex)
            {
                case 0:
                    return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.RegisterConsoleMenu);
                case 1:
                    return _consoleMenu.CreateConsoleMenu(ConsoleMenusType.LoginConsoleMenu);
                case 2:
                    return null;
            }
            return null;
        }
    }
}
