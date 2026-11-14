using Microsoft.Extensions.DependencyInjection;
using Warehouse.ConsoleMenus;
using Warehouse.Interfaces;
using Warehouse.ProgramManagers;
using Warehouse.ProgramRepositories;


class Program
{
    static void Main(string[] args)
    {
        string connectionString = "Server=comp\\SQLEXPRESS;Database=WarehouseSimulation;Trusted_Connection=True;TrustServerCertificate=True;";

        IDBConnection manager = new ConnectionManager(connectionString);
        IMessage message = new OIManager();

        WarehouseSQL warehouse = new WarehouseSQL(manager, message);
        ItemSQL item = new ItemSQL(manager, message);
        UserRepository userRepository = new UserRepository(manager, message);
        StoreRepository store = new StoreRepository(manager, message, item);
        AuthManager authManager = new AuthManager(userRepository, manager, message);
        ProgramInputManager inputManager = new ProgramInputManager(message);
        ConsoleMenu consoleMenu = new ConsoleMenu(message, authManager, userRepository, inputManager, store, item);
        var services = new ServiceCollection();
        services.AddTransient<ProgramInputManager>();
        

        IMenu? currentConsoleMenu = consoleMenu.CreateConsoleMenu(Warehouse.ConsoleMenusType.StartConsoleMenu);
        Console.WriteLine(currentConsoleMenu == null ? "Null" : "Not null");
        while (currentConsoleMenu != null)
        {
            currentConsoleMenu = currentConsoleMenu.Show();
        }

        
    }
}