//using Microsoft.Data.SqlClient;
//using WarehouseProgram.ProgramRepositories;
//using System.Data;
//using WarehouseProgram.ProgramEntities;
//using System.Reflection.Metadata.Ecma335;
//using WarehouseProgram.Interfaces;
//using WarehouseProgram.Enums;


//namespace WarehouseProgram.ProgramManagers
//{
//    public class AuthManager
//    {
//        private readonly UserRepository _userRepository;
//        private readonly IDBConnection _connection;
//        private readonly IOutput _output;

//        public AuthManager(UserRepository userRepository, IDBConnection connection, IOutput output)
//        {
//            _userRepository = userRepository;
//            _connection = connection;
//            _output = output;
//        }

//        public User? RegisterUser(string user_name, string user_email, string user_password, string user_role = "RegularUser", int? store_Id = null, int? warehouse_Id = null)
//        {
//            //bool isExist = _userRepository.IsUserExist(user_name);

//            //if (isExist is false)
//            //{
//            //    var result = PasswordHashing.HashPassword(user_password);
//            //    int userId = _userRepository.InsertUser(user_name, user_email, user_role, result.hash, result.salt, store_Id, warehouse_Id);
//            //    return new User(userId, user_name, user_email, result.hash, Enum.Parse<UserType>(user_role, ignoreCase: true), store_Id, warehouse_Id);
                
//            //}
//            //else
//                return null;
            
           
//        }

//        public User? VerifyUser(string user_name, string user_password)
//        {
//            //User? user = _userRepository.GetUserByUsername(user_name);

//            //if (user != null && PasswordHashing.VerifyPassword(user_password, user.PasswordHash, user.PasswordSalt))
//            //{
//            //    return user;
//            //}
//            return null;
            
//        }

//    }
//}

