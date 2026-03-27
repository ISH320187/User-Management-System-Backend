using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _userService.GetAllUsersAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create(User user) => Ok(await _userService.CreateUserAsync(user));




        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User login)
        {
            var user = await _userService.GetUserByIdAsync(login.Id);
            if (user == null || user.Password != login.Password)
                return Unauthorized("Invalid credentials");

            if (!user.IsActive)
                return BadRequest("User not active. Contact admin.");

            return Ok(user);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] User user)
        {

            var updatedUser = await _userService.UpdateUserAsync(id, user);

            if (updatedUser == null)
                return NotFound("User not found");

            return Ok(updatedUser);
        }



        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return BadRequest("Invalid user id");

            var deleted = await _userService.DeleteUserAsync(id);

            if (!deleted)
                return NotFound($"User with id '{id}' not found");

            return Ok(new { message = "User deleted successfully" });
        }



    }
}







