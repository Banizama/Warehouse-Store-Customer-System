using Microsoft.Data.SqlClient;
using System.Data;
using Warehouse.Interfaces;

namespace Warehouse.ProgramRepositories
{
    class WarehouseSQL
    {
        private readonly IDBConnection _connectionString;
        private readonly IOutput _message;
        
        // 1. insertWarehouse

        public WarehouseSQL(IDBConnection connectionString, IOutput output)
        {
            _connectionString = connectionString;
            _message = output;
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
