using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Data.Common;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramManagers;

namespace WarehouseProgram.ProgramRepositories
{
    public interface IUserRepository
    {
        public Task<User?> AddUserAsync(User user);
        public Task<(EntityState, int)> DeleteUserAsync(int id);
        public Task<User?> GetUserAsync(int id);
        public Task<bool> IsUserExist(string username);
    }

    public class UserRepository(AppDbContext context) : IUserRepository
    {
        //private readonly IDBConnection _connection;
        //private readonly IOutput _output;

        //public UserRepository(IDBConnection connection, IOutput output)
        //{
        //    _connection = connection;
        //    _output = output;
        //}
        //public Dictionary<int, string> GetAllUsersDict()
        //{
        //    string selectUsersQuery = "select user_id, user_name, user_email, user_role, store_id, warehouse_id from Users";
        //    Dictionary<int, string> users = new();

        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand(selectUsersQuery, connection))
        //        {

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                while (reader.Read())
        //                {
        //                    int id = reader.GetInt32(reader.GetOrdinal("user_id"));

        //                    string name = reader.GetString(reader.GetOrdinal("user_name"));

        //                    string email = reader.GetString(reader.GetOrdinal("user_email"));

        //                    string rawRole = reader.GetString(reader.GetOrdinal("user_role"));

        //                    UserType role = Enum.Parse<UserType>(rawRole, ignoreCase: true);

        //                    int storeIdOrdinal = reader.GetOrdinal("store_id");

        //                    int warehouseIdOrdinal = reader.GetOrdinal("warehouse_id");

        //                    string storeId = reader.IsDBNull(storeIdOrdinal) ? "Null" : $"{reader.GetInt32(storeIdOrdinal)}";
        //                    string warehouseId = reader.IsDBNull(warehouseIdOrdinal) ? "Null" : $"{reader.GetInt32(warehouseIdOrdinal)}";

        //                    if (role is not UserType.Admin)
        //                    {
        //                        users[id] = $"| {id,5} | {name,20} | {email,20} | {role,20} | {storeId,5} | {warehouseId,5} |";
        //                    }
        //                    //User user = new User(user_id, user_name, user_email, user_password_hash, user_salt_hash, enumRole, storeId);
        //                }
        //            }
        //        }
        //    }
        //    return users;
        //}




        //public bool DeleteUserById(int[] idsArray, int optionIndex)
        //{

        //    string deleteQuery = "delete from Users where user_id = @user_id";

        //    bool isDeleted = false;

        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand(deleteQuery, connection))
        //        {
        //            command.Parameters.Add("@user_id", SqlDbType.Int).Value = idsArray[optionIndex];

        //            try
        //            {
        //                command.ExecuteNonQuery();
        //                isDeleted = true;
        //                return isDeleted;
        //            }
        //            catch (Exception ex)
        //            {
        //                throw;
        //            }
        //        }
        //    }

        //}
        //public User? GetUserByUsername(string user_name)
        //{
        //    string selectQuery = "Select user_id, user_name, user_email, user_role, user_password_hash, user_salt_hash, store_id, warehouse_id from Users where user_name = @Username and user_name collate Latin1_General_CS_AS = @Username";
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand(selectQuery, connection))
        //        {

        //            SqlParameter usernameParameter = new SqlParameter
        //            {
        //                ParameterName = "@Username",
        //                Value = user_name
        //            };
        //            command.Parameters.Add(usernameParameter);

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    try
        //                    {
        //                        int id = reader.GetInt32(reader.GetOrdinal("user_id"));
        //                        string name = reader.GetString(reader.GetOrdinal("user_name"));
        //                        string email = reader.GetString(reader.GetOrdinal("user_email"));
        //                        string rawRole = reader.GetString(reader.GetOrdinal("user_role"));
        //                        UserType role = Enum.Parse<UserType>(rawRole, ignoreCase: true);
        //                        string password = reader.GetString(reader.GetOrdinal("user_password_hash"));
        //                        string salt = reader.GetString(reader.GetOrdinal("user_salt_hash"));
        //                        int storeIdOrdinal = reader.GetOrdinal("store_id");
        //                        int warehouseIdOrdinal = reader.GetOrdinal("warehouse_id");

        //                        int? storeId = reader.IsDBNull(storeIdOrdinal) ? null : reader.GetInt32(storeIdOrdinal);
        //                        int? warehouseId = reader.IsDBNull(warehouseIdOrdinal) ? null : reader.GetInt32(warehouseIdOrdinal);

        //                        //return new User(id, name, email, password, role, storeId, warehouseId);
        //                        return null;
        //                    }
        //                    catch (Exception)
        //                    {
        //                        throw;
        //                    }
        //                }
        //                else return null;
        //            }
        //        }  
        //    }
        //}

        //public int InsertUser(string username, string email, string role, string passwordHash, string passwordSalt, int? storeId = null, int? warehouseId = null)
        //{
        //    string insertQuery = "insert into Users values(@user_name, @user_email, @user_role, @user_password_hash, @user_salt_hash, @store_id, @warehouse_id)";
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand(insertQuery, connection))
        //        {
        //            command.Parameters.Add("@user_name", SqlDbType.VarChar).Value = username;

        //            command.Parameters.Add("@user_email", SqlDbType.VarChar).Value = email;

        //            command.Parameters.Add("@user_role", SqlDbType.VarChar).Value = role;

        //            command.Parameters.Add("@user_password_hash", SqlDbType.VarChar).Value = passwordHash;

        //            command.Parameters.Add("@user_salt_hash", SqlDbType.VarChar).Value = passwordSalt;

        //            if (storeId is null) command.Parameters.Add("@store_id", SqlDbType.VarChar).Value = DBNull.Value;
        //            else command.Parameters.Add("@store_id", SqlDbType.Int).Value = storeId;


        //            if (warehouseId is null) command.Parameters.Add("@warehouse_id", SqlDbType.VarChar).Value = DBNull.Value;
        //            else command.Parameters.Add("@warehouse_id", SqlDbType.Int).Value = warehouseId;

        //            User? user = GetUserByUsername(username);

        //            if (user is null) return Convert.ToInt32(command.ExecuteScalar());

        //            else return -1; // user already exists

        //        }
        //    }
        //}

        //public bool IsUserExist(string name)
        //{
        //    User? user = GetUserByUsername(name);
        //    return user == null ? false : true;
        //}

        //public bool GetAllUsersTable()
        //{
        //    string selectProcedure = "sp_GetAllUsersTable";
        //    bool isSuccess = false;
        //    using (SqlConnection connection = _connection.CreateConnection())
        //    {
        //        using (SqlCommand command = new SqlCommand(selectProcedure, connection))
        //        {
        //            command.CommandType = CommandType.StoredProcedure;

        //            using (SqlDataReader reader = command.ExecuteReader())
        //            {
        //                if (!reader.HasRows) { isSuccess = false; }
        //                else
        //                {
        //                    Console.Write($" {reader.GetName(0),-7} |");
        //                    Console.Write($" {reader.GetName(1),-20} |");
        //                    Console.Write($" {reader.GetName(2),-20} |");
        //                    Console.Write($" {reader.GetName(3),-10} |");
        //                    Console.Write($" {reader.GetName(4),-50} |");
        //                    Console.Write($" {reader.GetName(5),-30} |");
        //                    Console.WriteLine();
        //                    Console.WriteLine(new string('-', 155));
        //                    while (reader.Read())
        //                    {
        //                        Console.Write($" {reader.GetInt32(0),-7} |");
        //                        Console.Write($" {reader.GetString(1),-20} |");
        //                        Console.Write($" {reader.GetString(2),-20} |");
        //                        Console.Write($" {reader.GetString(3),-10} |");
        //                        Console.Write($" {reader.GetString(4),-50} |");
        //                        Console.Write($" {reader.GetString(5),-30} |");
        //                        Console.WriteLine();

        //                    }
        //                    isSuccess = true;
        //                }
        //            }
        //        }
        //    }
        //    return isSuccess;
        //}


        public Task<User?> AddUserAsync(User user)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsUserExist(string username)
        {
            return await context.Users.AnyAsync(u => u.Username == username);
        }

        public async Task<(EntityState, int)> DeleteUserAsync(int id)
        {
            var user = await context.Users.FirstOrDefaultAsync(i => i.Id == id);
            if (user is null)
                return (EntityState.Unchanged, 0);

            try
            {
                context.Users.Remove(user);
                int affectedRows = await context.SaveChangesAsync();
                return (EntityState.Deleted, affectedRows);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<User?> GetUserAsync(int id)
        {
            return await context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }
    }
}