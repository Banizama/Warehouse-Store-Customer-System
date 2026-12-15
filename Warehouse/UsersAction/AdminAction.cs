using System.Data;
using System.Runtime.CompilerServices;
using WarehouseProgram.ConsoleMenus;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.UsersAction
{
    public class AdminAction : IRoleAction
    {
        private readonly IOutput _output;
        private readonly ProgramInputManager _inputManager;
        private readonly UserRepository _userRepository;
            

        public AdminAction(IOutput output, ProgramInputManager inputManager, UserRepository userRepository)
        {
            _output = output;
            _inputManager = inputManager;
            _userRepository = userRepository;
                
        }

        public void RoleAction()
        {
            bool flag = true;
            while (flag)
            {
                int optionIndex = _inputManager.ArrowControls("==========| Choose desirable action |==========", ["Create User", "Delete User", "Go Back"]);
                switch (optionIndex)
                {
                    case 0:
                        CreateUser();
                        break;
                    case 1:
                        DeleteUser();
                        break;
                    case 2:
                        flag = false;
                        break;
                    default:
                        _output.WriteLine("Invalid action");
                        break;
                }
            }
        }

        private void DeleteUser()
        {
            //Dictionary<int, string> users = _userRepository.GetAllUsersDict();

            //string[] usersArray = users.Values.Append("Leave without deleting" ).ToArray();
            //int[] idsArray = users.Keys.ToArray();

            //if (usersArray.Length == 0)
            //{
            //    if (_output is IColoredConsoleOutput coloredOutput)
            //    {
            //        coloredOutput.Clear();
            //        coloredOutput.WriteLineWithColor("No users to delete in database", ConsoleColor.DarkGray);
            //        coloredOutput.WriteLineWithColor("Press any key to proceed", ConsoleColor.DarkGreen);
            //        Console.ReadKey(true);
            //    }
            //}
            //else
            //{


            //    int optionIndex = _inputManager.ArrowControls("==========| Choose user you want to delete |==========", usersArray);
            
            //    if (optionIndex == usersArray.Length - 1)
            //    {
            //        return;
            //    }
            //    else
            //    {

            //        //bool isDeleted = _userRepository.DeleteUserById(idsArray, optionIndex);
            //        bool isDeleted = false;

            //        if(_output is IColoredConsoleOutput output)
            //        {
            //            if (isDeleted)
            //            {
            //                output.WriteLineWithColor("User's been deleted successfully", ConsoleColor.DarkGreen);
            //            }
            //            else
            //            {
            //                output.WriteLineWithColor("Something went wrong, user was not deleted", ConsoleColor.DarkRed);
            //            }
            //        }   
            //    }
            //}
        }

        private void CreateUser()
        {

            bool flag = true;

            while (flag == true)
            {
                _output.WriteLine("==========| Create User |==========");
                string name = _inputManager.StringValueInput("Type username: ");

                string email = _inputManager.StringValueInput("Type email: ");

                string password = _inputManager.StringValueInput("Type password: ");

                //var passwordResult = PasswordHashing.HashPassword(password);

                int optionIndex = _inputManager.ArrowControls("======| Choose user role |======", [$"{UserType.RegularUser}", $"{UserType.StoreWorker}", $"{UserType.WarehouseWorker}", $"{UserType.Admin}"]);

                string? userRole = null;

                while (userRole == null)
                {
                    userRole = optionIndex switch
                    {
                        0 => $"{UserType.RegularUser}",
                        1 => $"{UserType.StoreWorker}",
                        2 => $"{UserType.WarehouseWorker}",
                        3 => $"{UserType.Admin}",
                        _ => null
                    };

                    if (userRole == null) _output.WriteLine("Invalid user role, please try again");
                }
                int? storeId = null;
                int? warehouseId = null;
                if (userRole == $"{UserType.StoreWorker}")
                {
                    storeId = _inputManager.IntValueInput("Type store id: ");
                }
                else if (userRole == $"{UserType.WarehouseWorker}")
                {
                    warehouseId = _inputManager.IntValueInput("Type warehouse id: ");
                }
                //User? user = _authManager.RegisterUser(name, email, password, userRole, storeId, warehouseId);
                User? user = null;
                if (user is null)
                {
                    if (_output is IColoredConsoleOutput output)
                    {
                        output.WriteLineWithColor("Such user already exists, please try again", ConsoleColor.DarkRed);
                        output.WriteWithColor("Press any key to proceed", ConsoleColor.DarkRed);
                        Console.ReadKey(true);
                    }
                }
                else
                {
                    if (_output is IColoredConsoleOutput output)
                    {
                        output.WriteLineWithColor("User has been added successfully", ConsoleColor.DarkGreen);
                        output.WriteWithColor("Press any key to proceed", ConsoleColor.DarkGreen);
                        Console.ReadKey(true);
                        flag = false;
                    }
                }
            }
        }
    }
}
