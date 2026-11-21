using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarehouseProgram.Interfaces;

public interface IDBConnection
{
     public SqlConnection CreateConnection();
}

namespace WarehouseProgram.ProgramManagers
{
    public class ConnectionManager : IDBConnection
    {
        private readonly string _connectionString;
        private readonly IOutput _output;

        public ConnectionManager(string connectionString, IOutput output)
        {
            _connectionString = connectionString;
            _output = output;
        }

        public SqlConnection CreateConnection()
        {
            try
            {
                SqlConnection connection = new SqlConnection(_connectionString);
                connection.Open();
                //Console.WriteLine("Connected succesfully");
                return connection;
            }
            catch (Exception ex)
            {
                _output.WriteLine($"{ex.Message}");
                throw;
            }
        }
    }
}
