using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WarehouseAPI.Dtos.ItemDtos;
using WarehouseAPI.Dtos.UserDtos;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseAPI.Controllers
{
    [Route("api/user")]
    [ApiController]
    public class UserController(IUserRepository userRepository) : ControllerBase
    {
        [HttpDelete("delete/id")]
        public async Task<ActionResult<UserDeleteResultDto>> DeleteUserAsync(int id)
        {

            var result = new UserDeleteResultDto();
            //int affectedRows = 0;

            try
            {
                (EntityState state, int rows) = await userRepository.DeleteUserAsync(id);
                result = new UserDeleteResultDto
                {
                    IsSuccess = rows > 0,
                    AffectedRows = rows,
                    DeletedId = id,
                    Error = state is EntityState.Unchanged ? "No user with the given id was found" : ""
                };
                if (!string.IsNullOrEmpty(result.Error)) return NotFound(result);
            }
            catch (Exception ex)
            {
                result = new UserDeleteResultDto
                {
                    IsSuccess = false,
                    AffectedRows = 0,
                    DeletedId = id,
                    Error = ex.InnerException?.Message ?? ex.Message
                };
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserInfoResponseDto>> ShowUserInfoAsync(int id)
        {
            User? user = await userRepository.GetUserAsync(id);
            if (user is null)
            {
                return NotFound("User with the given id was not found");
            }

            var result = new UserInfoResponseDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role.ToString()
            };

            return Ok(result);
        }
    }
}
