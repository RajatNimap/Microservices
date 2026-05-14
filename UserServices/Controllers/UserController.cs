using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserServices.Model;
using UserServices.Service;

namespace UserServices.Controllers
{
    [ApiController]
    [Route("users")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IAuthServices _auth;

        public UserController(IUserService userService, IAuthServices auth  )
        {
            _userService = userService;
            _auth = auth;
        }

        // CREATE
        [HttpPost]
        public async Task<IActionResult> AddUser(UserModal user)
        {
            var result = await _userService.AddUserAsync(user);

            if (!result)
            {
                return BadRequest("User not added");
            }

            return Ok(new
            {
                Message = "User added successfully"
            });
        }

        // READ ALL
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUser();

            return Ok(users);
        }

        // READ BY ID
        [Authorize(Roles = "user")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetUserById(id);

            if (user == null)
            {
                return NotFound("User not found");
            }

            return Ok(user);
        }

        // UPDATE
        [Authorize(Roles="manager")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserModal user)
        {
            var result = await _userService.UpdateUser(id, user);

            if (!result)
            {
                return NotFound("User not found");
            }

            return Ok(new
            {
                Message = "User updated successfully"
            });
        }

        // DELETE
        [Authorize(Roles = "manager")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUser(id);

            if (!result)
            {
                return NotFound("User not found");
            }

            return Ok(new
            {
                Message = "User deleted successfully"
            });
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModal model)
        {
            var token = await _auth.Autentication(model);

            if (token == null)
            {
                return Unauthorized(new
                {
                    Message = "Invalid email or password"
                });
            }

            return Ok(new
            {
                Token = token
            });
        }
    }
}