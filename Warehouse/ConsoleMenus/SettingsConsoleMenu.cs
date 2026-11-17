using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Interfaces;
using Warehouse.ProgramEntities;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;

namespace Warehouse.ConsoleMenus
{
    class SettingsConsoleMenu : IMenu
    {
        private readonly IOutput _message;
        private readonly User _user;
        private readonly UserRepository _userRepository;
        private readonly ProgramInputManager _inputManager;
        private readonly ConsoleMenu _consoleMenu;

        public SettingsConsoleMenu(User user, IOutput message, UserRepository userRepository, ProgramInputManager inputManager, ConsoleMenu consoleMenu)
        {
            _message = message;
            _user = user;
            _userRepository = userRepository;
            _inputManager = inputManager;
            _consoleMenu = consoleMenu;
        }

        public IMenu? Show()
        {
            _message.WriteLine("==========| Settings Menu |==========");
            //_inputManager.ArrowControls("");
            return  null;
        }
    }
}
