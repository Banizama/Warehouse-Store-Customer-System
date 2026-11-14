

using System.Xml.Serialization;
using Warehouse.Interfaces;
using Warehouse.ProgramManagers;

namespace Warehouse.ConsoleMenus
{
    class StartConsoleMenu : IMenu
    {
        private readonly IMessage _message;
        private readonly AuthManager _authManager;
        private readonly ProgramInputManager _inputManager;
        private readonly ConsoleMenu _consoleMenu;

        public StartConsoleMenu(IMessage message, AuthManager authManager, ProgramInputManager inputManager, ConsoleMenu consoleMenu)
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
