using Microsoft.EntityFrameworkCore;
using System.Data;
using WarehouseProgram.ProgramEntities.Items;

namespace WarehouseProgram.ProgramRepositories
{
    public interface IItemRepository
    {
        public Task<Item?> GetItemByIdAsync(int id);
        public Task<List<Item>> GetItemsByWarehouseIdAsync(int? warehouseId);
        //public List<Item> GetItems();
        public Task<(EntityState, int)> DeleteItemAsync(int id);
        public Task<Item> ChangeItem(Item item);
        public Task<List<Item>> GetItemsListAsync();
        public Task<Item?> AddItemAsync(Item item);
    }

    public class ItemSQL(AppDbContext context) : IItemRepository
    {
        //private readonly IDBConnection _connection;
        //private readonly IOutput _output;
        //private readonly

        //2. getallitemsformcertainwarehouse
        //3. finditemacrossallwarehouses outer join

        //public ItemSQL(IDBConnection connection, IOutput coloredConsoleOutput)
        //{
        //    _connection = connection;
        //    _output = coloredConsoleOutput;
        //}


        //public void GetItemsInShop(int store_id)
        //{
        //    string selectQuery = "SELECT item_id, item_title, item_description, item_price, warehouse_id, store_id FROM Items WHERE store_id = @Store_id";


        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        SqlCommand command = new SqlCommand(selectQuery, connection);

        //        SqlParameter storeIdParameter = new SqlParameter()
        //        {
        //            ParameterName = "@Store_id",
        //            Value = store_id
        //        };
        //        command.Parameters.Add(storeIdParameter);


        //        SqlDataReader reader = command.ExecuteReader();

        //        WriteLineItemsTable(reader);
        //    }
        //}
        //public int InsertItemPart(SqlCommand command, Item item, string item_type)
        //{
        //    command.CommandText = "insert into AllItems.Items (" +
        //                          "item_title, item_description, item_price, warehouse_id, item_type, store_id)" +
        //                          "values (@item_title, @item_description, @item_price, @warehouse_id, @item_type, @store_id); " +
        //                          "select scope_identity();";


        //    command.Parameters.Add("@item_title", SqlDbType.VarChar).Value = item.ItemTitle;

        //    command.Parameters.Add("@item_description", SqlDbType.VarChar).Value = item.ItemDescription;

        //    command.Parameters.Add("@item_price", SqlDbType.Decimal).Value = item.ItemPrice;

        //    command.Parameters.Add("@warehouse_id", SqlDbType.Int).Value = item.WarehouseId;

        //    string itemType = item.ItemType = item_type;
        //    command.Parameters.Add("@item_type", SqlDbType.VarChar).Value = itemType;

        //    if (item.StoreId is null)
        //    {
        //        command.Parameters.Add("@store_id", SqlDbType.VarChar).Value = DBNull.Value;
        //    }
        //    else command.Parameters.Add("@store_id", SqlDbType.VarChar).Value = item.StoreId;


        //    return Convert.ToInt32(command.ExecuteScalar());
        //}

        //public void DeleteItemPart(SqlCommand command, int itemId)
        //{
        //    command.Parameters.Clear();

        //    command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

        //    command.CommandText = "delete from AllItems.Items where item_id = @item_id";

        //    command.ExecuteNonQuery();
        //}

        //public void ChangeItemStoreIdInfo(int newStoreId, int itemId)
        //{
        //    string updateStoreIdQuery = "update AllItems.Items set store_id = @store_id where item_id = @item_id";

        //    using var connection = _connection.CreateConnection();

        //    using var command = new SqlCommand(updateStoreIdQuery, connection);

        //    command.Parameters.Add("@store_id", SqlDbType.Int).Value = newStoreId;
        //    command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

        //    command.ExecuteNonQuery();
        //}

        //public void InsertItemWithTransaction(Item item, ItemType itemType)
        //{
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlTransaction transaction = connection.BeginTransaction())
        //        {
        //            using (SqlCommand command = new SqlCommand())
        //            {
        //                command.Connection = connection;
        //                command.Transaction = transaction;

        //                try
        //                {
        //                    int itemId = InsertItemPart(command, item, $"{itemType}");
        //                    item.ItemId = itemId;

        //                    item.InsertItemData(command);

        //                    command.ExecuteNonQuery();

        //                    transaction.Commit();
        //                    _output.WriteLine("Both record are written to database");
        //                }
        //                catch (Exception ex)
        //                {
        //                    _output.WriteLine($"Commit exception type {ex.GetType()}");
        //                    _output.WriteLine($"Message: {ex.Message} ");

        //                    try
        //                    {
        //                        transaction.Rollback();
        //                    }
        //                    catch (Exception ex2)
        //                    {
        //                        _output.WriteLine($"Rollback exception type {ex2.GetType()}");
        //                        _output.WriteLine($"Message: {ex2.Message}");
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        //public Item? GetItemById(int itemId, ItemType itemType)
        //{
        //    Item? result = null;

        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand())
        //        {
        //            command.Connection = connection;

        //            string selectFurniture = "select * from AllItems.Items i inner join AllItems.FurnitureItems fi on i.item_id = fi.item_id and i.item_id = @item_id";

        //            string selectElectronic = "select * from AllItems.Items i inner join AllItems.ElectronicItems ei on i.item_id = ei.item_id and i.item_id = @item_id";

        //            string selectFood = "select * from AllItems.Items i inner join AllItems.DairyProducts dp on i.item_id = dp.item_id and i.item_id = @item_id";


        //            switch (itemType)
        //            {
        //                case ItemType.Electronic:
        //                    command.CommandText = selectElectronic;
        //                    break;
        //                case ItemType.Food:
        //                    command.CommandText = selectFood;
        //                    break;
        //                case ItemType.Furniture:
        //                    command.CommandText = selectFurniture;
        //                    break;
        //            }
        //            command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

        //            result = GetItemByType(itemType, command);
        //        }
        //    }
        //    return result;
        //}

        //private Item? GetItemByType(ItemType itemType, SqlCommand command)
        //{
        //    Item? result = null;
        //    using (SqlDataReader reader = command.ExecuteReader())
        //    {
        //        if (reader.Read())
        //        {
        //            switch (itemType)
        //            {
        //                case ItemType.Electronic:
        //                    result = new ElectronicItem(reader.GetString(reader.GetOrdinal("item_title")),
        //                                                 reader.GetString(reader.GetOrdinal("item_description")),
        //                                                 reader.GetDecimal(reader.GetOrdinal("item_price")),
        //                                                 reader.GetInt32(reader.GetOrdinal("warehouse_id")),
        //                                                 reader.GetInt32(reader.GetOrdinal("item_waranty")),
        //                                                 reader.IsDBNull(reader.GetOrdinal("store_id")) ? null : reader.GetInt32(reader.GetOrdinal("store_id")));
        //                    result.ItemId = reader.GetInt32(reader.GetOrdinal("item_id"));
        //                    break;

        //                case ItemType.Food:
        //                    result = new FoodProductItem(reader.GetString(reader.GetOrdinal("item_title")),
        //                                                 reader.GetString(reader.GetOrdinal("item_description")),
        //                                                 reader.GetDecimal(reader.GetOrdinal("item_price")),
        //                                                 reader.GetInt32(reader.GetOrdinal("warehouse_id")),
        //                                                 reader.GetDateTime(reader.GetOrdinal("expiration_date")),
        //                                                 reader.GetString(reader.GetOrdinal("ingredients")),
        //                                                 reader.IsDBNull(reader.GetOrdinal("store_id")) ? null : reader.GetInt32(reader.GetOrdinal("store_id")));
        //                    result.ItemId = reader.GetInt32(reader.GetOrdinal("item_id"));
        //                    break;

        //                case ItemType.Furniture:
        //                    result = new FurnitureItem(reader.GetString(reader.GetOrdinal("item_title")),
        //                                               reader.GetString(reader.GetOrdinal("item_description")),
        //                                               reader.GetDecimal(reader.GetOrdinal("item_price")),
        //                                               reader.GetInt32(reader.GetOrdinal("warehouse_id")),
        //                                               reader.GetInt32(reader.GetOrdinal("item_width")),
        //                                               reader.GetInt32(reader.GetOrdinal("item_height")),
        //                                               reader.GetInt32(reader.GetOrdinal("item_depth")),
        //                                               reader.IsDBNull(reader.GetOrdinal("store_id")) ? null : reader.GetInt32(reader.GetOrdinal("store_id")));
        //                    result.ItemId = reader.GetInt32(reader.GetOrdinal("item_id"));
        //                    break;
        //            }
        //        }
        //        else result = null;
        //    }
        //    return result;
        //}

        //public Dictionary<int, (string itemInfo, ItemType itemType, int storeId)> GetItemsByWarehouseId(int storeId)
        //{
        //    Dictionary<int, (string, ItemType, int)> itemsDict = new Dictionary<int, (string, ItemType, int)>();

        //    string selectItemsQuery = "select item_id, item_title, item_description, item_price, item_type, store_id, warehouse_id " +
        //                              "from AllItems.Items " +
        //                              "where warehouse_id = @warehouse_id";

        //    using var connection = _connection.CreateConnection();
        //    using var command = new SqlCommand(selectItemsQuery, connection);

        //    command.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;

        //    using var reader = command.ExecuteReader();

        //    while (reader.Read())
        //    {
        //        itemsDict[reader.GetInt32(reader.GetOrdinal("item_id"))] =
        //        (
        //            $"| {reader.GetInt32(reader.GetOrdinal("item_id")),5} | {reader.GetString(reader.GetOrdinal("item_title")),15} | {reader.GetString(reader.GetOrdinal("item_description")),20} | {reader.GetDecimal(reader.GetOrdinal("item_price")),10} | {reader.GetInt32(reader.GetOrdinal("store_id")),5} | {reader.GetInt32(reader.GetOrdinal("warehouse_id")),5} |",
        //            Enum.Parse<ItemType>(reader.GetString(reader.GetOrdinal("item_type"))),
        //            reader.IsDBNull(reader.GetOrdinal("store_id")) ? -1 : reader.GetInt32(reader.GetOrdinal("store_id"))
        //        );
        //    }
        //    return itemsDict;
        //}

        //public Dictionary<int, (string itemInfo, ItemType itemType)> GetItemsByStoreId(int storeId)
        //{
        //    Dictionary<int, (string, ItemType)> itemsDict = new Dictionary<int, (string, ItemType)>();

        //    string selectItemsQuery = "select item_id, item_title, item_description, item_price, item_type, warehouse_id " +
        //                              "from AllItems.Items " +
        //                              "where store_id = @store_id";

        //    using var connection = _connection.CreateConnection();
        //    using var command = new SqlCommand(selectItemsQuery, connection);

        //    command.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;

        //    using var reader = command.ExecuteReader();

        //    while (reader.Read())
        //    {
        //        itemsDict[reader.GetInt32(reader.GetOrdinal("item_id"))] =
        //        (
        //            $"| {reader.GetInt32(reader.GetOrdinal("item_id")),5} | {reader.GetString(reader.GetOrdinal("item_title")),15} | {reader.GetString(reader.GetOrdinal("item_description")),20} | {reader.GetDecimal(reader.GetOrdinal("item_price")),10} | {reader.GetInt32(reader.GetOrdinal("warehouse_id")),5} |"
        //            , Enum.Parse<ItemType>(reader.GetString(reader.GetOrdinal("item_type")))
        //        );
        //    }

        //    return itemsDict;
        //}

        //private string? SelectItemTypeFromDbById(int itemId)
        //{
        //    string selectQuery = "select item_type from AllItems.Items where item_id = @item_id";
        //    string? itemType = null;
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand(selectQuery, connection))
        //        {
        //            command.Parameters.Add("@item_id", SqlDbType.VarChar).Value = itemId;

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    itemType = reader.IsDBNull(0) ? "Empty" : reader.GetString(0);
        //                }
        //                else itemType = null;
        //            }

        //        }
        //    }
        //    return itemType;
        //}

        //public bool DeleteItemByIdWithTransaction(int itemId)
        //{
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlTransaction transaction = connection.BeginTransaction())
        //        {
        //            using (SqlCommand command = new SqlCommand())
        //            {
        //                command.Transaction = transaction;
        //                command.Connection = connection;

        //                bool isSuccess = false;

        //                try
        //                {
        //                    string? itemType = SelectItemTypeFromDbById(itemId);
        //                    if (itemType is not null)
        //                    {
        //                        if (itemType == $"{ItemType.Electronic}")
        //                        {
        //                            ElectronicItem.DeleteElectronicItemData(command, itemId);
        //                        }
        //                        else if (itemType == $"{ItemType.Food}")
        //                        {
        //                            FoodProductItem.DeleteFoodItemData(command, itemId);
        //                        }
        //                        else if (itemType == $"{ItemType.Furniture}")
        //                        {
        //                            FurnitureItem.DeleteFurnitureItemData(command, itemId);
        //                        }
        //                        else isSuccess = false;
        //                    }
        //                    else return false;

        //                    DeleteItemPart(command, itemId);

        //                    transaction.Commit();
        //                    isSuccess = true;
        //                }
        //                catch (Exception ex)
        //                {
        //                    _output.WriteLine($"Commit exception type {ex.GetType()}");
        //                    _output.WriteLine($"Message: {ex.Message} ");
        //                    _output.WriteLine(ex.StackTrace);
        //                    isSuccess = false;

        //                    try
        //                    {
        //                        transaction.Rollback();
        //                    }
        //                    catch (Exception ex2)
        //                    {
        //                        _output.WriteLine($"Rollback exception type {ex2.GetType()}");
        //                        _output.WriteLine($"Message: {ex2.Message}");
        //                        _output.WriteLine(ex2.StackTrace);
        //                    }
        //                }
        //                return isSuccess;
        //            }
        //        }
        //    }
        //}

        //public void WriteLineItemsTable(SqlDataReader reader)
        //{
        //    if (!reader.HasRows) { _output.WriteLine("No items in this warehouse"); }
        //    else
        //    {
        //        _output.Write($" {reader.GetName(0),-10} |");
        //        _output.Write($" {reader.GetName(1),-20} |");
        //        _output.Write($" {reader.GetName(2),-30} |");
        //        _output.Write($" {reader.GetName(3),-10} |");
        //        _output.Write($" {reader.GetName(4),-15} |");
        //        _output.Write($" {reader.GetName(5),-15} |");
        //        _output.WriteLine("");
        //        _output.WriteLine(new string('-', 100));
        //        while (reader.Read())
        //        {
        //            _output.Write($" {reader.GetInt32(0),-10} |");
        //            if (string.IsNullOrEmpty(reader.GetString(1)) && _output is IColoredConsoleOutput coloredConsoleOutput1)
        //            {
        //                coloredConsoleOutput1.WriteWithColor("No title...", ConsoleColor.DarkRed);
        //            }
        //            else { _output.Write($"{reader.GetString(1),-20}"); }
        //            _output.Write("  |");

        //            if (string.IsNullOrEmpty(reader.GetString(2)))
        //            {
        //                if (_output is IColoredConsoleOutput coloredConsoleOutput)
        //                {
        //                    coloredConsoleOutput.WriteWithColor("No description...", ConsoleColor.DarkRed);
        //                }

        //            }
        //            else { _output.WriteLine($"{reader.GetString(2),-30}"); }
        //            _output.WriteLine("  |");
        //            _output.WriteLine($" {reader.GetDecimal(3),-10} |");
        //            _output.WriteLine($" {reader.GetInt32(4),-20} |");
        //            _output.WriteLine($" {reader.GetInt32(5),-20} |");
        //            _output.WriteLine("");
        //        }
        //    }
        //}

        //public Task<Item?> GetItemByIdAsync(int id)
        //{
        //    return
        //}

        public async Task<List<Item>> GetItemsListAsync()
        {
            return await context.Items.ToListAsync();
        }

        public async Task<List<Item>> GetItemsByWarehouseIdAsync(int? id)
        {
            if (id is not null)
            {
                return await context.Items.Where(i => i.WarehouseId == id).ToListAsync<Item>();
            }
            else return new();
        }

        public async Task<(EntityState, int)> DeleteItemAsync(int id)
        {

            var item = await context.Items.FirstOrDefaultAsync(i => i.ItemId == id);
            if (item is null)
                return (EntityState.Unchanged, 0);

            try
            {
                context.Items.Remove(item);
                int affectedRows = await context.SaveChangesAsync();
                return (EntityState.Deleted, affectedRows);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Item?> GetItemByIdAsync(int id)
        {
            return await context.Items.FirstOrDefaultAsync(i => i.ItemId == id);
        }

        public async Task<Item?> AddItemAsync(Item item)
        {
            await context.Items.AddAsync(item);
            await context.SaveChangesAsync();
            return item;
        }
        public Task<Item> ChangeItem(Item item)
        {
            throw new NotImplementedException();
        }
    }
}