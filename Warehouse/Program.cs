//using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography.X509Certificates;
using WarehouseProgram.ConsoleMenus;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;
using WarehouseProgram.UsersAction;

namespace WarehouseProgram;
public class Program
{
    static void Main(string[] args)
    {
        //string connectionString = "Server=comp\\SQLEXPRESS;Database=WarehouseSimulation;Trusted_Connection=True;TrustServerCertificate=True;";

        //IOutput output = new ConsoleOutputManager();
        //IDBConnection manager = new ConnectionManager(connectionString, output);

        //ProgramInputManager inputManager = new ProgramInputManager(output);
        //ItemSQL item = new ItemSQL();
        //ItemManager itemCreatorManager = new ItemManager(inputManager, item, output);
        //WarehouseRepository warehouse = new WarehouseRepository(manager, output);
        //UserRepository userRepository = new UserRepository(manager, output);
        //StoreRepository store = new StoreRepository(manager, output, item);
        //AuthManager authManager = new AuthManager(userRepository, manager, output);
        //UserActionCreator actionCreator = new UserActionCreator(itemCreatorManager, warehouse, item, store, output, inputManager, userRepository, authManager);
        //ConsoleMenu consoleMenu = new ConsoleMenu(output, authManager, userRepository, inputManager, store, item, itemCreatorManager, warehouse, actionCreator);
        ////var services = new ServiceCollection();
        ////services.AddTransient<ProgramInputManager>();


        //IMenu? currentConsoleMenu = consoleMenu.CreateConsoleMenu(ConsoleMenusType.StartConsoleMenu);
        //Console.WriteLine(currentConsoleMenu == null ? "Null" : "Not null");
        //try
        //{
        //    while (currentConsoleMenu != null)
        //    {
        //        currentConsoleMenu = currentConsoleMenu.Show();
        //    }
        //}
        //catch (Exception ex)
        //{
        //    output.WriteLine($"{ex.GetType()}");
        //    output.WriteLine($"{ex.Message}");
        //    output.WriteLine($"{ex.StackTrace}");



        //}
    }
}