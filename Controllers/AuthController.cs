using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI_JWT.Models;
using WebAPI_JWT.Services;

namespace WebAPI_JWT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AuthController(JwtService jwtService)
        {
            _jwtService = jwtService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(LoginModel login)
        {
            if (login.Username == "admin" && login.Password == "password")
            {
                var token = _jwtService.GenerateToken(login.Username);

                return Ok(new
                {
                    Token = token
                });
            }

            return Unauthorized();
        }
    }
}
