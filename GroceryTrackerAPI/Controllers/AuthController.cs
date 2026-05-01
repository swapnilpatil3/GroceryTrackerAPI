using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApp.DAL;
using TaskApp.Model;
using TaskApp.Service;

namespace GroceryTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly TaskApplicationContext _context;
        private readonly JwtService _jwt;

        public AuthController(TaskApplicationContext context, JwtService jwt)
        {
            _context = context;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return Ok("User Registered");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginModel login)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x =>
                x.UserName == login.UserName &&
                x.Password == login.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var token = _jwt.GenerateToken(user.UserName, user.Role);

            return Ok(new
            {
                message = "Login Successful",
                token = token
            });
        }
    }
}
