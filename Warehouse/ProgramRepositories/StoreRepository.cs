using Microsoft.Data.SqlClient;
using WarehouseProgram.ProgramEntities;
using System.Data;
using WarehouseProgram.Interfaces;

namespace WarehouseProgram.ProgramRepositories
{
    public class StoreRepository 
    {
        private readonly IDBConnection _connection;
        private readonly IOutput _output;
        private readonly ItemSQL _itemRepository;

        public StoreRepository(IDBConnection connection, IOutput output, ItemSQL itemRepository)
        {
            _connection = connection;
            _output = output;
            _itemRepository = itemRepository;
        }

        //public Store? GetStoreByStoreId(int? storeId)
        //{
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        string getStoreQuery = "select store_id, store_name from Stores where store_id = @store_id";
        //        using (SqlCommand command = new SqlCommand(getStoreQuery, connection))
        //        {
        //            if (storeId is not null)
        //            {
        //                SqlParameter store_idParameter = new SqlParameter()
        //                {
        //                    ParameterName = "@store_id",
        //                    SqlDbType = SqlDbType.Int,
        //                    Value = storeId
        //                };
        //                command.Parameters.Add(store_idParameter);

        //                using (SqlDataReader reader = command.ExecuteReader())
        //                {
        //                    if (reader.HasRows && reader.Read())
        //                        return new Store(reader.GetInt32(0), reader.GetString(1));
        //                    else return null;
        //                }
        //            }
        //            else return null;
        //        }
        //    }
        //}
    }
}
