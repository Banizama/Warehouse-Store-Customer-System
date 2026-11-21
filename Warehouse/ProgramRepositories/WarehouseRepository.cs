using Microsoft.Data.SqlClient;
using System.Data;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;

namespace WarehouseProgram.ProgramRepositories
{
    public class WarehouseRepository
    {
        private readonly IDBConnection _connection;
        private readonly IOutput _output;
        
        // 1. insertWarehouse

        public WarehouseRepository(IDBConnection connection, IOutput output)
        {
            _connection = connection;
            _output = output;
        }

        public Warehouse? GetWarehouseById(int id)
        {
            using (SqlConnection connection = _connection.CreateConnection())
            {
                string queryString = "select warehouse_id, warehouse_name from Warehouses where @warehouse_id = warehouse_id";

                using (SqlCommand command = new SqlCommand(queryString, connection))
                {
                    command.Parameters.Add("@warehouse_id", SqlDbType.VarChar).Value = id;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int warehouseId = reader.GetInt32(reader.GetOrdinal("warehouse_id"));
                            string warehouseName = reader.GetString(reader.GetOrdinal("warehouse_name"));
                            return new Warehouse(warehouseId, warehouseName);
                        }
                        else return null;
                    }
                }
            }
        }
            //public void GetAllWarehouseItems()
            //{
            //    string selectProcedure = "sp_GetAllWarehouses";

            //    using (SqlConnection connection = _connectionString.CreateConnection())
            //    {
            //        using (SqlCommand command = new SqlCommand(selectProcedure, connection))
            //        {
            //            command.CommandType = CommandType.StoredProcedure;
            //            using (SqlDataReader reader = command.ExecuteReader())
            //            {
            //                if (!reader.HasRows) { _message.Print("The Warehouses table is EMPTY!"); }
            //                else
            //                {

            //                    _message.PrintAndStay($" {reader.GetName(0),-20} |");
            //                    _message.PrintAndStay($" {reader.GetName(1),-30} |");
            //                    _message.PrintAndStay($" {reader.GetName(2),-20} |");
            //                    _message.PrintAndStay($" {reader.GetName(3),-30} |");
            //                    _message.Print();
            //                    _message.Print(new string('-', 27 * reader.FieldCount + 4));

            //                    while (reader.Read())
            //                    {
            //                        _message.PrintAndStay($" {reader.GetInt32(0),-20} |");
            //                        _message.PrintAndStay($" {reader.GetString(1),-30} |");
            //                        _message.PrintAndStay($" {reader.GetInt32(2),-20} |");
            //                        _message.PrintAndStay($" {reader.GetInt32(3),-30} |");
            //                    }
            //                }
            //            }
            //        }

            //    }
            //    Console.WriteLine();
            //}
        }
    }
