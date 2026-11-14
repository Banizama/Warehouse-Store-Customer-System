

namespace Warehouse.ProgramEntities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public string Role { get; set; }
        public int? StoreId{ get; set; }

        public User(int id, string username, string email, string passwordHash, string passwordSalt, string role, int? storeId)
        {
            Id = id;
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            Role = role;
            StoreId = storeId;
        }
    
    }
}
