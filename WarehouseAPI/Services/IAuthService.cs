using WarehouseAPI.Dtos.UserDtos;
using WarehouseProgram.ProgramEntities.Users;

namespace WarehouseAPI.Services
{
    public interface IAuthService
    {
        public Task<string?> LoginUserAsync(UserLoginDto reaquest);
        public Task<RegularUser?> RegisterUserAsync(RegisterUserDto request);
    }
}
