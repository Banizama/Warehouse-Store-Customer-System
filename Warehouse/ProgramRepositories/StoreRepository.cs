using Microsoft.Data.SqlClient;
using Warehouse.ProgramEntities;
using System.Data;

namespace Warehouse.ProgramRepositories
{
    public class StoreRepository
    {
        private readonly IDBConnection _connection;
        private readonly IMessage _message;
        private readonly ItemSQL _itemRepository;

        public StoreRepository(IDBConnection connection, IMessage message, ItemSQL itemRepository)
        {
            _connection = connection;
            _message = message;
            _itemRepository = itemRepository;
        }

        public Store? GetStoreByShopId(int storeId)
        {
            using (SqlConnection connection = _connection.CreateConnection())
            {
                string getStoreQuery = "select store_id, store_name from Stores where store_id = @store_id";
                using (SqlCommand command = new SqlCommand(getStoreQuery, connection))
                {
                    SqlParameter store_idParameter = new SqlParameter()
                    {
                        ParameterName = "@store_id",
                        SqlDbType = SqlDbType.Int,
                        Value = storeId
                    };
                    command.Parameters.Add(store_idParameter);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows && reader.Read())    
                            return new Store(reader.GetInt32(0), reader.GetString(1));
                        else return null;
                    }
                }
            }
        }
    }
}
