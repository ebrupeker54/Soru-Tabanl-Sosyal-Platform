using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Services;
using System;
using System.Threading.Tasks;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginService _loginService;

        public LoginController(LoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            if (loginDto == null || string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
            {
                return BadRequest(new { error = "Geçersiz istek" });
            }

            // Burada kullanıcı kimlik doğrulama işlemini LoginService üzerinden yapın
            bool isAuthenticated = _loginService.AuthenticateUser(loginDto.Username, loginDto.Password);
            if (isAuthenticated)
            {
                return Ok(new { message = "Giriş başarılı", username = loginDto.Username });
            }
            else
            {
                return Unauthorized(new { error = "Kullanıcı adı veya şifre yanlış" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllLogin()
        {
            try
            {
                var login = await _loginService.GetAllLoginAsync();
                return Ok(login);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateLogin([FromBody] LoginDto loginDto)
        {
            try
            {
                var login = new Login
                {
                    Username = loginDto.Username,
                    Password = loginDto.Password
                };
                var createdLogin = await _loginService.CreateLoginAsync(login);
                return Ok(createdLogin);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateLogin(int id, [FromBody] LoginDto loginDto)
        {
            try
            {
                var updatedLogin = await _loginService.UpdateLoginAsync(id, loginDto);
                if (updatedLogin == null)
                {
                    return NotFound();
                }
                return Ok(updatedLogin);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteLogin(int id)
        {
            try
            {
                var deletedLogin = await _loginService.DeleteLoginAsync(id);
                if (deletedLogin == null)
                {
                    return NotFound();
                }
                return Ok(deletedLogin);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
