using Microsoft.Data.SqlClient;
using System.Data;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities;

namespace WarehouseProgram.ProgramRepositories
{
    public class UserRepository
    {
        private readonly IDBConnection _connectionString;
        private readonly IOutput _output;

        public UserRepository(IDBConnection connection, IOutput output)
        {
            _connectionString = connection;
            _output = output;
        }
        //public List<User> GetAllUsersList()
        //{
        //    List<User> usersList = new();
        //    string selectProcedure = "sp_GetAllUsersTable";
        //    using (SqlConnection connection = _connectionString.CreateConnection())
        //    {
        //        SqlCommand command = new SqlCommand(selectProcedure, connection);
        //        command.CommandType = CommandType.StoredProcedure;
        //        SqlDataReader reader = command.ExecuteReader();
        //        if (reader.HasRows)
        //        {
        //            while (reader.Read())
        //            {
        //                int user_id = reader.GetInt32(0); 

        //                string user_name = reader.GetString(1);
                        
        //                string user_email = reader.GetString(2);

        //                string user_role = reader.GetString(3);

        //                UserType enumRole = Enum.TryParse<UserType>(user_role, true, out UserType result) ? result : throw new ArgumentException("Invalid user role");

        //                string user_password_hash = reader.GetString(4);

        //                string user_salt_hash = reader.GetString(5);

        //                int? storeId = reader.GetInt32(6);

        //                User user = new User(user_id, user_name, user_email, user_password_hash, user_salt_hash, enumRole, storeId);

        //                usersList.Add(user);
        //            }
        //        }
        //    }
        //    return usersList;
        //}
        public User? GetUserByUsername(string user_name)
        {
            string selectQuery = "Select user_id, user_name, user_email, user_role, user_password_hash, user_salt_hash, store_id, warehouse_id from Users where user_name = @Username and user_name collate Latin1_General_CS_AS = @Username";
            using (SqlConnection connection = _connectionString.CreateConnection())
            {
                SqlCommand command = new SqlCommand(selectQuery, connection);
                SqlParameter usernameParameter = new SqlParameter
                {
                    ParameterName = "@Username",
                    Value = user_name
                };
                command.Parameters.Add(usernameParameter);

                using SqlDataReader reader = command.ExecuteReader();
                {
                    if (reader.Read())
                    {
                        try
                        {
                            int id = reader.GetInt32(reader.GetOrdinal("user_id"));
                            string name = reader.GetString(reader.GetOrdinal("user_name"));
                            string email = reader.GetString(reader.GetOrdinal("user_email"));
                            string rawRole = reader.GetString(reader.GetOrdinal("user_role"));
                            UserType role = Enum.Parse<UserType>(rawRole, ignoreCase: true);
                            string password = reader.GetString(reader.GetOrdinal("user_password_hash"));
                            string salt= reader.GetString(reader.GetOrdinal("user_aslt_hash"));
                            int storeId = reader.GetInt32(reader.GetOrdinal("store_id"));
                            int warehouseId = reader.GetInt32(reader.GetOrdinal("warehouse_id"));

                            return new User(id, name, email, password, salt, role, storeId, warehouseId);

                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                    else return null;
                }   
            }
            
        }

        public void GetAllUsersTable()
        {
            string selectProcedure = "sp_GetAllUsersTable";
            using (SqlConnection connection = _connectionString.CreateConnection())
            {
                SqlCommand command = new SqlCommand(selectProcedure, connection);
                command.CommandType = CommandType.StoredProcedure;
                SqlDataReader reader = command.ExecuteReader();
                if (!reader.HasRows) { _output.Write("The Users table is EMPTY"); }
                else
                {
                    Console.Write($" {reader.GetName(0),-7} |");
                    Console.Write($" {reader.GetName(1),-20} |");
                    Console.Write($" {reader.GetName(2),-20} |");
                    Console.Write($" {reader.GetName(3),-10} |");
                    Console.Write($" {reader.GetName(4),-50} |");
                    Console.Write($" {reader.GetName(5),-30} |");
                    Console.WriteLine();
                    Console.WriteLine(new string('-', 155));
                    while (reader.Read())
                    {
                        Console.Write($" {reader.GetInt32(0),-7} |");
                        Console.Write($" {reader.GetString(1),-20} |");
                        Console.Write($" {reader.GetString(2),-20} |");
                        Console.Write($" {reader.GetString(3),-10} |");
                        Console.Write($" {reader.GetString(4),-50} |");
                        Console.Write($" {reader.GetString(5),-30} |");
                        Console.WriteLine();

                    }
                }
            }
        }
    }
}