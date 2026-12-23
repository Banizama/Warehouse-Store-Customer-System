using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration.UserSecrets;
using System.Security.Claims;
using System.Text.Json.Serialization;
using WarehouseAPI.Dtos.UserDtos;
using WarehouseAPI.Services;
using WarehouseProgram;
using WarehouseProgram.Enums;
using WarehouseProgram.ProgramEntities;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService, IUserRepository userRepository, IItemRepository itemRepository) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<ActionResult<string>> LoginUser(UserLoginDto request)
        {
            string? token = await authService.LoginUserAsync(request);

            if (token is null)
            {
                return BadRequest("Invalid username or password");
            }
            return Ok(token);
        }
    

        [HttpPost("register")]
        public async Task<ActionResult<UserResponseDto>> RegisterUser(RegisterUserDto request) 
        {
            List<string> errors = new();
            (DataValidationService.InputIsValid(request.Password, request.Username, request.Email)).ForEach(error => errors.Add(error));

            bool isUserExist = await userRepository.IsUserExist(request.Username);
            if (isUserExist)
            {
                errors.Add("Such user already exists");
            }
                

                if (errors.Any())
                {
                    return BadRequest(errors);
                }
                else
                {
                var user = await authService.RegisterUserAsync(request);
                if (user is not null)
                {
                    return Ok(
                        new UserResponseDto
                        {
                            Id = user.Id,
                            Username = user.Username
                        });
                }
                else return BadRequest(new List<string> { "Such user already exist" });
            }
        }

        [Authorize]
        [HttpGet("personal-page")]
        public async Task<ActionResult<object>> AuthorizedUsersOnly()
        {
            var rawUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var username = User.FindFirstValue(ClaimTypes.Name);

            int? parsedUserId = int.TryParse(rawUserId, out int result) == true ? result : null;

            if (parsedUserId is int userId)
            {
                User? receivedUser = await userRepository.GetUserAsync(userId);

                if (receivedUser is User && receivedUser.Role == Enum.Parse<UserType>("WarehouseWorker"))
                {
                    var worker = new WarehouseUser(itemRepository)
                    {
                        Id = receivedUser.Id,
                        Username = receivedUser.Username,
                        Email = receivedUser.Email,
                        Role = receivedUser.Role,
                        WarehouseId = receivedUser.WarehouseId
                    };
                    await worker.UserAction();

                    return Ok(worker);
                }
                else
                {
                    return NotFound("No user was found");
                }
            }
            else
            {
                return NotFound("No user was found");
            }
        }
    }
}
