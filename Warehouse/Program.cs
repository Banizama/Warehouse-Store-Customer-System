using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography.X509Certificates;
using Warehouse.ConsoleMenus;
using Warehouse.Enums;
using Warehouse.Interfaces;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;


class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=comp\\SQLEXPRESS;Database=WarehouseSimulation;Trusted_Connection=True;TrustServerCertificate=True;";

        IOutput output = new ConsoleOutputManager();
        IDBConnection manager = new ConnectionManager(connectionString, output);

        ProgramInputManager inputManager = new ProgramInputManager(output);
        ItemSQL item = new ItemSQL(manager, output);
        ItemCreatorManager itemCreatorManager = new ItemCreatorManager(inputManager, item, output);
        WarehouseSQL warehouse = new WarehouseSQL(manager, output);
        UserRepository userRepository = new UserRepository(manager, output);
        StoreRepository store = new StoreRepository(manager, output, item);
        AuthManager authManager = new AuthManager(userRepository, manager, output);
        ConsoleMenu consoleMenu = new ConsoleMenu(output, authManager, userRepository, inputManager, store, item, itemCreatorManager);
        var services = new ServiceCollection();
        services.AddTransient<ProgramInputManager>();


        IMenu? currentConsoleMenu = consoleMenu.CreateConsoleMenu(ConsoleMenusType.StartConsoleMenu);
        Console.WriteLine(currentConsoleMenu == null ? "Null" : "Not null");
        try
        {
            while (currentConsoleMenu != null)
            {
                currentConsoleMenu = currentConsoleMenu.Show();
            }
        }
        catch (Exception ex)
        {
            output.WriteLine($"{ex.GetType()}");
            output.WriteLine($"{ex.Message}");
            output.WriteLine($"{ex.StackTrace}");



        }
    }
}