using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using Warehouse.Enums;
using Warehouse.Interfaces;
using Warehouse.ProgramEntities.Items;

namespace Warehouse.ProgramRepositories
{
    public class ItemSQL
    {
        private readonly IDBConnection _connection;
        private readonly IOutput  _output;

        // 2. getallitemsformcertainwarehouse
        // 3. finditemacrossallwarehouses outer join

        public ItemSQL(IDBConnection connection, IOutput coloredConsoleOutput)
        {
            _connection = connection;
            _output = coloredConsoleOutput;
        }
   

        public void GetItemsInShop(int store_id)
        {
            string selectQuery = "SELECT item_id, item_title, item_description, item_price, warehouse_id, store_id FROM Items WHERE store_id = @Store_id";


            using (SqlConnection connection = _connection.CreateConnection())
            {
                SqlCommand command = new SqlCommand(selectQuery, connection);
                
                SqlParameter storeIdParameter = new SqlParameter()
                {
                    ParameterName = "@Store_id",
                    Value = store_id
                };
                command.Parameters.Add(storeIdParameter);


                SqlDataReader reader = command.ExecuteReader();

                WriteLineItemsTable(reader);
            }
        }

        public void InsertItemWithTransaction(Item item, ItemType itemType)
        {
            using (SqlConnection connection = _connection.CreateConnection())
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.Connection = connection;
                        command.Transaction = transaction;

                        try
                        {
                            int itemId = InsertItemPart(command, item, $"{itemType}");
                            item.ItemId = itemId;
                            if (itemType == ItemType.Electronic && item is ElectronicItem electronic)
                            {
                                command.Parameters.Add("@item_waranty", SqlDbType.Int).Value = electronic.ItemWarranty;

                                command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

                                command.CommandText = "insert into AllItems.ElectronicItems(item_waranty, item_id) values(@item_waranty, @item_id)";
                            }
                            else if (itemType == ItemType.Food && item is FoodProductItem food)
                            {
                                command.Parameters.Add("@expiration_date", SqlDbType.DateTime).Value = food.ExpirationDate;
                                
                                command.Parameters.Add("@ingredients", SqlDbType.VarChar).Value = food.Ingredients;

                                command.Parameters.Add("@item_id", SqlDbType.Int).Value = food.ItemId;

                                command.CommandText = "insert into AllItems.DairyProducts(expiration_date, ingredients, item_id) values(@expiration_date, @ingredients,  @item_id)";
                            }
                            else if (itemType == ItemType.Furniture && item is FurnitureItem furniture)
                            {
                                command.Parameters.Add("@item_width", SqlDbType.Int).Value = furniture.FurnitureWidth;

                                command.Parameters.Add("@item_height", SqlDbType.Int).Value = furniture.FurnitureHeight;

                                command.Parameters.Add("@item_depth", SqlDbType.Int).Value = furniture.FurnitureDepth;

                                command.Parameters.Add("@item_id", SqlDbType.Int).Value = furniture.ItemId;

                                command.CommandText = "insert into AllItems.FurnitureItems(item_width, item_height, item_depth, item_id) values(@item_width, @item_height, @item_depth, @item_id)";
                            }

                            command.ExecuteNonQuery();

                            transaction.Commit();
                            _output.WriteLine("Both record are written to database");
                        }
                        catch (Exception ex)
                        {
                            _output.WriteLine($"Commit exception type {ex.GetType()}");
                            _output.WriteLine($"Message: {ex.Message} ");

                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception ex2)
                            {
                                _output.WriteLine($"Rollback exception type {ex2.GetType()}");
                                _output.WriteLine($"Message: {ex2.Message}");
                            }
                        }
                    }
                }
            }
        }

        public int InsertItemPart(SqlCommand command, Item item, string item_type)
        {
             command.CommandText = "insert into AllItems.Items (" +
                                                  "item_title, item_description, item_price, warehouse_id, item_type)" +
                                                  "values (@item_title, @item_description, @item_price, @warehouse_id, @item_type); " +
                                                  "select scope_identity();";

            
            command.Parameters.Add("@item_title", SqlDbType.VarChar).Value = item.ItemTitle;

            command.Parameters.Add("@item_description", SqlDbType.VarChar).Value = item.ItemDescription;

            command.Parameters.Add("@item_price", SqlDbType.Decimal).Value = item.ItemPrice;

            command.Parameters.Add("@warehouse_id", SqlDbType.Int).Value = item.WarehouseId;

            string itemType = item.ItemType = item_type;
            command.Parameters.Add("@item_type", SqlDbType.VarChar).Value = itemType;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        
        public void InsertItem(string itemTitle, string itemDescription, int itemPrice, int warehouseID)
        {
            string insertProcedure = "sp_InsertItem";

            using (SqlConnection connection = _connection.CreateConnection())
            {
                SqlCommand command = new SqlCommand(insertProcedure, connection);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter itemTitleParameter = new SqlParameter
                {
                    ParameterName = "@item_title",
                    Value = itemTitle
                };
                command.Parameters.Add(itemTitleParameter);

                SqlParameter itemDescriptionParameter = new SqlParameter
                {
                    ParameterName = "@item_description",
                    Value = itemDescription
                };
                command.Parameters.Add(itemDescriptionParameter);

                SqlParameter itemPriceParameter = new SqlParameter
                {
                    ParameterName = "@item_price",
                    Value = itemPrice
                };
                command.Parameters.Add(itemPriceParameter);

             

                SqlParameter warehouseIDParameter = new SqlParameter
                {
                    ParameterName = "@warehouse_id",
                    Value = warehouseID
                };
                command.Parameters.Add(warehouseIDParameter);

                command.ExecuteNonQuery();
            }
        }

        public void WriteLineItemsTable(SqlDataReader reader)
        {
            if (!reader.HasRows) { _output.WriteLine("No items in this warehouse"); }
            else
            {
                _output.Write($" {reader.GetName(0),-10} |");
                _output.Write($" {reader.GetName(1),-20} |");
                _output.Write($" {reader.GetName(2),-30} |");
                _output.Write($" {reader.GetName(3),-10} |");
                _output.Write($" {reader.GetName(4),-15} |");
                _output.Write($" {reader.GetName(5),-15} |");
                _output.WriteLine("");
                _output.WriteLine(new string('-', 100));
                while (reader.Read())
                {
                    _output.Write($" {reader.GetInt32(0),-10} |");
                    if (string.IsNullOrEmpty(reader.GetString(1)) && _output is IColoredConsoleOutput coloredConsoleOutput1)
                    {
                        coloredConsoleOutput1.WriteBadText("No title...");
                    }
                    else { _output.Write($"{reader.GetString(1),-20}"); }
                    _output.Write("  |");

                    if (string.IsNullOrEmpty(reader.GetString(2)))
                    {
                        if (_output is IColoredConsoleOutput coloredConsoleOutput)
                        {
                            coloredConsoleOutput.WriteBadText("No description...");
                        }

                    }
                    else { _output.WriteLine($"{reader.GetString(2),-30}"); }
                    _output.WriteLine("  |");
                    _output.WriteLine($" {reader.GetDecimal(3),-10} |");
                    _output.WriteLine($" {reader.GetInt32(4),-20} |");
                    _output.WriteLine($" {reader.GetInt32(5),-20} |");
                    _output.WriteLine("");
                }
            }
        }
    }
}