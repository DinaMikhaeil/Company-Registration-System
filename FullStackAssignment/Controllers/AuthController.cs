using FullStackAssignment.DTOs;
using FullStackAssignment.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FullStackAssignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        public AuthController(IAuthService auth) => _auth = auth;

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            try
            {
                var (access, refresh) = await _auth.AuthenticateAsync(dto.UserName, dto.Password);
                return Ok(new { accessToken = access, refreshToken = refresh });
            }
            catch (Exception ex) { return Unauthorized(new { error = ex.Message }); }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshDto dto)
        {
            try
            {
                var (access, refresh) = await _auth.RefreshTokenAsync(dto.RefreshToken);
                return Ok(new { accessToken = access, refreshToken = refresh });
            }
            catch { return Unauthorized(); }
        }
    }
}
