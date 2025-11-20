using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextApi.Dtos;
using NextApi.Models;
using NextApi.Repositories;

namespace NextApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _userRepository;

        public UsersController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return Ok((UserDto?)null);
            }

            return Ok(MapToDto(user));
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult<int>> Create([FromBody] CreateUserRequest request)
        {
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
            {
                return BadRequest("User with this email already exists");
            }

            if (request.Password != request.ConfirmPassword)
            {
                return BadRequest("Passwords don't match");
            }

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var userId = await _userRepository.CreateAsync(user);
                return Ok(userId);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            var existingUser = await _userRepository.GetByIdAsync(id);
            if (existingUser == null)
            {
                return BadRequest("User not found");
            }

            // Проверяем email на уникальность для других пользователей
            var userWithSameEmail = await _userRepository.GetByEmailAsync(request.Email);
            if (userWithSameEmail != null && userWithSameEmail.Id != id)
            {
                return BadRequest("Email is already taken by another user");
            }

            // Обновляем поля
            existingUser.FirstName = request.FirstName;
            existingUser.LastName = request.LastName;
            existingUser.Email = request.Email;
            existingUser.UserName = request.Email;

            await _userRepository.UpdateAsync(existingUser);
            return Ok();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> Delete(int id)
        {
            await _userRepository.DeleteAsync(id);
            return Ok();
        }

        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt
            };
        }
    }
}