using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IDBConnection
{
    SqlConnection CreateConnection();
}

namespace Warehouse.ProgramManagers
{
    public class ConnectionManager : IDBConnection
    {
        private readonly string _connectionString;

        public ConnectionManager(string connectionString)
        {
            _connectionString = connectionString;
        }

        public SqlConnection CreateConnection()
        {
            SqlConnection connection = new SqlConnection(_connectionString);
            connection.Open();
            //Console.WriteLine("Connected succesfully");
            return connection;
        }
    }


}
