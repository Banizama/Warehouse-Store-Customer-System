using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using Warehouse.ProgramEntities.Items;

namespace Warehouse.ProgramRepositories
{
    public class ItemSQL
    {
        private readonly IDBConnection _connection;
        private readonly IMessage _message;

        // 2. getallitemsformcertainwarehouse
        // 3. finditemacrossallwarehouses outer join

        public ItemSQL(IDBConnection connection, IMessage message)
        {
            _connection = connection;
            _message = message;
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

                PrintItemsTable(reader);
            }
        }

        public int InsertItemPart(SqlCommand command, Item item)
        {
             command.CommandText = "insert into AllItems.Items (" +
                                                  "item_title, item_description, item_price, warehouse_id, item_type)" +
                                                  "values (@item_title, @item_description, @item_price, @warehouse_id, @item_type); " +
                                                  "select scope_identity();";

            
            command.Parameters.Add("@item_title", SqlDbType.VarChar).Value = item.ItemTitle;

            command.Parameters.Add("@item_description", SqlDbType.VarChar).Value = item.ItemDescription;

            command.Parameters.Add("@item_price", SqlDbType.Decimal).Value = item.ItemPrice;

            command.Parameters.Add("@warehouse_id", SqlDbType.Int).Value = item.WarehouseId;

            string itemType = item.ItemType = "Electronic";
            command.Parameters.Add("@item_type", SqlDbType.VarChar).Value = itemType;

            return Convert.ToInt32(command.ExecuteScalar());
        }

        public void InsertElectronicItem(ElectronicItem electronicItem)
        {

            using(SqlConnection connection = _connection.CreateConnection())
            {
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    using (SqlCommand command = new SqlCommand())
                    {
                        command.Connection = connection;
                        command.Transaction = transaction;

                        try
                        {
                            int itemId = InsertItemPart(command, electronicItem);
                            electronicItem.ItemId = itemId;

                            command.CommandText = "insert into AllItems.ElectronicItems(" +
                                                  "item_waranty, item_id) " +
                                                  "values(@item_waranty, @item_id)";
                            
                            command.Parameters.Add("@item_waranty", SqlDbType.Int).Value = electronicItem.ItemWaranty;

                            command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

                            command.ExecuteNonQuery();

                            transaction.Commit();
                            _message.Print("Both record are written to database");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Commit exception type {0}", ex.GetType());
                            Console.WriteLine("  Message: {0}", ex.Message);

                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception ex2)
                            {
                                Console.WriteLine("Rollback exception type {0}", ex2.GetType());
                                Console.WriteLine("  Message: {0}", ex2.Message);
                            }
                        }
                    }
                }
            }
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

        public void PrintItemsTable(SqlDataReader reader)
        {
            if (!reader.HasRows) { _message.Print("No items in this warehouse"); }
            else
            {
                _message.PrintAndStay($" {reader.GetName(0),-10} |");
                _message.PrintAndStay($" {reader.GetName(1),-20} |");
                _message.PrintAndStay($" {reader.GetName(2),-30} |");
                _message.PrintAndStay($" {reader.GetName(3),-10} |");
                _message.PrintAndStay($" {reader.GetName(4),-15} |");
                _message.PrintAndStay($" {reader.GetName(5),-15} |");
                _message.Print();
                _message.Print(new string('-', 100));
                while (reader.Read())
                {
                    _message.PrintAndStay($" {reader.GetInt32(0),-10} |");
                    if (string.IsNullOrEmpty(reader.GetString(1)))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        _message.PrintAndStay($"{"No title...",-20}");
                        Console.ResetColor();
                    }
                    else { _message.PrintAndStay($"{reader.GetString(1),-20}"); }
                    _message.PrintAndStay("  |");

                    if (string.IsNullOrEmpty(reader.GetString(2)))
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        _message.PrintAndStay($"{"No description...",-30}");
                        Console.ResetColor();
                    }
                    else { Console.Write($"{reader.GetString(2),-30}"); }
                    Console.Write("  |");
                    Console.Write($" {reader.GetDecimal(3),-10} |");
                    Console.Write($" {reader.GetInt32(4),-20} |");
                    Console.Write($" {reader.GetInt32(5),-20} |");
                    Console.WriteLine();
                }
            }
        }

        public void GetItemsByWarehouse(int warehouse_id)
        {
            string selectQuery = "SELECT item_id, item_title, item_description, item_price, warehouse_name " +
                                 "FROM Items inner " +
                                 "JOIN Warehouses ON Items.warehouse_id = Warehouses.warehouse_id " +
                                 "WHERE Warehouses.warehouse_id = @Warehouse_id";

            using (SqlConnection connection = _connection.CreateConnection())
            {
                SqlCommand command = new SqlCommand(selectQuery, connection);
                SqlParameter warehouse_idParamter = new SqlParameter
                {
                    ParameterName = "@Warehouse_id",
                    Value = warehouse_id
                };
                command.Parameters.Add(warehouse_idParamter);
                SqlDataReader reader = command.ExecuteReader();

                PrintItemsTable(reader);
                }

            }
        
        public void GetAllItems()
        {
            string selectProcedure = "sp_GetAllItems";

            using (SqlConnection connection = _connection.CreateConnection())
            {
                SqlCommand command = new SqlCommand(selectProcedure, connection);
                command.CommandType = CommandType.StoredProcedure;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.HasRows) { Console.WriteLine("Table Items is EMPTY!"); }

                    else
                    {
                        _message.PrintAndStay($" {reader.GetName(0),-10} |");
                        _message.PrintAndStay($" {reader.GetName(1),-20} |");
                        _message.PrintAndStay($" {reader.GetName(2),-30} |");
                        _message.PrintAndStay($" {reader.GetName(3),-10} |");
                        _message.PrintAndStay($" {reader.GetName(4),-15} |");
                        Console.WriteLine();
                        Console.WriteLine(new string('-', 100));
                        while (reader.Read())
                        {
                            Console.Write($" {reader.GetInt32(0),-10} |");
                            if (string.IsNullOrEmpty(reader.GetString(1)))
                            {
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                _message.PrintAndStay($"{"No title...",-20}");
                                Console.ResetColor();
                            }
                            else { Console.Write($"{reader.GetString(1),-20}"); }
                            Console.Write("  |");

                            if (string.IsNullOrEmpty(reader.GetString(2)))
                            {
                                Console.ForegroundColor = ConsoleColor.DarkRed;
                                Console.Write($"{"No description...",-30}");
                                Console.ResetColor();
                            }
                            else { Console.Write($"{reader.GetString(2),-30}"); }
                            Console.Write("  |");
                            Console.Write($" {reader.GetDecimal(3),-10} |");
                            Console.Write($" {reader.GetInt32(4),-15} |");
                            Console.WriteLine();
                        }

                    }

                }
                //Console.WriteLine();
            }
        }
    }
}