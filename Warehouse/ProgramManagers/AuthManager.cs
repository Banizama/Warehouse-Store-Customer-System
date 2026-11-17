using Microsoft.Data.SqlClient;
using Warehouse.ProgramRepositories;
using System.Data;
using Warehouse.ProgramEntities;
using System.Reflection.Metadata.Ecma335;
using Warehouse.Interfaces;


namespace Warehouse.ProgramManagers
{
    public class AuthManager
    {
        private readonly UserRepository _userRepository;
        private readonly IDBConnection _connection;
        private readonly IOutput _output;

        public AuthManager(UserRepository userRepository, IDBConnection connection, IOutput output)
        {
            _userRepository = userRepository;
            _connection = connection;
            _output = output;
        }

        public User? RegisterUser(string user_name, string user_email, string user_password, string user_role = "Buyer")
        {
            
            string insertProcedure = "sp_RegisterUser";
            using (SqlConnection connection = _connection.CreateConnection())
            {
                SqlCommand command = new SqlCommand(insertProcedure, connection);
                command.CommandType = CommandType.StoredProcedure;

                SqlParameter user_name_Parameter = new SqlParameter
                {
                    ParameterName = "@user_name",
                    Value = user_name
                };
                command.Parameters.Add(user_name_Parameter);

                SqlParameter user_email_Parameter = new SqlParameter
                {
                    ParameterName = "@user_email",
                    Value = user_email
                };
                command.Parameters.Add(user_email_Parameter);

                SqlParameter user_role_Parameter = new SqlParameter
                {
                    ParameterName = "@user_role",
                    Value = user_role
                };
                command.Parameters.Add(user_role_Parameter);

                (string user_password_hash, string user_salt_hash) = PasswordHashing.HashPassword(user_password);

                SqlParameter user_password_hash_Parameter = new SqlParameter
                {
                    ParameterName = "@user_password_hash",
                    Value = user_password_hash
                };
                command.Parameters.Add(user_password_hash_Parameter);

                SqlParameter user_salt_hash_Parameter = new SqlParameter
                {
                    ParameterName = "@user_salt_hash",
                    Value = user_salt_hash
                };
                command.Parameters.Add(user_salt_hash_Parameter);

                User? user = null;
                user = _userRepository.GetUserByUsername(user_name);
                if (user == null)
                {
                    command.ExecuteNonQuery();

                    return _userRepository.GetUserByUsername(user_name); ;
                }
                else
                {
                    return null;
                }
            }
               
            
        }

        public User? VerifyUser(string user_name, string user_password)
        {
            User? user = _userRepository.GetUserByUsername(user_name);

            if (user != null && PasswordHashing.VerifyPassword(user_password, user.PasswordHash, user.PasswordSalt))
            {
                return user;
            }
            return null;
        }

    }
}

