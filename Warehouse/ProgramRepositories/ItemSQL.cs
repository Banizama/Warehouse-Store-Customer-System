using Microsoft.Data.SqlClient;
using System.Data;
using System.Reflection.PortableExecutable;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramManagers;

namespace WarehouseProgram.ProgramRepositories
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
        public int InsertItemPart(SqlCommand command, Item item, string item_type)
        {
             command.CommandText = "insert into AllItems.Items (" +
                                   "item_title, item_description, item_price, warehouse_id, item_type, store_id)" +
                                   "values (@item_title, @item_description, @item_price, @warehouse_id, @item_type, @store_id); " +
                                   "select scope_identity();";


            command.Parameters.Add("@item_title", SqlDbType.VarChar).Value = item.ItemTitle;

            command.Parameters.Add("@item_description", SqlDbType.VarChar).Value = item.ItemDescription;

            command.Parameters.Add("@item_price", SqlDbType.Decimal).Value = item.ItemPrice;

            command.Parameters.Add("@warehouse_id", SqlDbType.Int).Value = item.WarehouseId;

            string itemType = item.ItemType = item_type;
            command.Parameters.Add("@item_type", SqlDbType.VarChar).Value = itemType;

            if (item.StoreId is null)
            {
                command.Parameters.Add("@store_id", SqlDbType.VarChar).Value = DBNull.Value;
            }
            else command.Parameters.Add("@store_id", SqlDbType.VarChar).Value = item.StoreId;


            return Convert.ToInt32(command.ExecuteScalar());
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

                            item.InsertItemData(command);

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


        
        //public void InsertItem(string itemTitle, string itemDescription, int itemPrice, int warehouseID)
        //{
        //    string insertProcedure = "sp_InsertItem";

        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        SqlCommand command = new SqlCommand(insertProcedure, connection);
        //        command.CommandType = CommandType.StoredProcedure;

        //        SqlParameter itemTitleParameter = new SqlParameter
        //        {
        //            ParameterName = "@item_title",
        //            Value = itemTitle
        //        };
        //        command.Parameters.Add(itemTitleParameter);

        //        SqlParameter itemDescriptionParameter = new SqlParameter
        //        {
        //            ParameterName = "@item_description",
        //            Value = itemDescription
        //        };
        //        command.Parameters.Add(itemDescriptionParameter);

        //        SqlParameter itemPriceParameter = new SqlParameter
        //        {
        //            ParameterName = "@item_price",
        //            Value = itemPrice
        //        };
        //        command.Parameters.Add(itemPriceParameter);

             

        //        SqlParameter warehouseIDParameter = new SqlParameter
        //        {
        //            ParameterName = "@warehouse_id",
        //            Value = warehouseID
        //        };
        //        command.Parameters.Add(warehouseIDParameter);

        //        command.ExecuteNonQuery();
        //    }
        //}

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
                        coloredConsoleOutput1.WriteWithColor("No title...", ConsoleColor.DarkRed);
                    }
                    else { _output.Write($"{reader.GetString(1),-20}"); }
                    _output.Write("  |");

                    if (string.IsNullOrEmpty(reader.GetString(2)))
                    {
                        if (_output is IColoredConsoleOutput coloredConsoleOutput)
                        {
                            coloredConsoleOutput.WriteWithColor("No description...", ConsoleColor.DarkRed);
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