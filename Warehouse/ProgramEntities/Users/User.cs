using System.Text.Json.Serialization;
using WarehouseProgram.Enums;

namespace WarehouseProgram.ProgramEntities.Users
{
    [JsonDerivedType(typeof(WarehouseUser), typeDiscriminator: "WarehouseUser")]
    //[JsonDerivedType(typeof(RegularUser), typeDiscriminator: "RegularUser")]
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public UserType Role { get; set; }
        public int? StoreId{ get; set; }
        public int? WarehouseId { get; set; }

       public async virtual Task UserAction() { }
    
    }
}
