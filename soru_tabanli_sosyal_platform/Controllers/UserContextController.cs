using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Services;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserContextController : ControllerBase
    {
        private readonly UserContextService _usercontextService;
        public UserContextController(UserContextService usercontextService)
        {
            _usercontextService = usercontextService;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllUserContext()
        {
            try
            {
                var usercontext = await _usercontextService.GetAllUserContextAsync();
                return Ok(usercontext);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateUserContext([FromBody] UserContextDto userContextDto)
        {
            try
            {
                var userContext = new UserContext
                {
                    Image = userContextDto.Image,
                    name = userContextDto.name,
                    surname = userContextDto.surname,
                    resume = userContextDto.resume,
                };
                var createdUserContext = await _usercontextService.CreateUserContextAsync(userContext);
                return Ok(createdUserContext);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateUserContext(int id, [FromBody] UserContextDto usercontextDto)
        {
            try
            {
                var updatedUserContext = await _usercontextService.UpdateUserContextAsync(id, usercontextDto);
                if (updatedUserContext == null)
                {
                    return NotFound();
                }
                return Ok(updatedUserContext);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteUserContext(int id)
        {
            try
            {
                var deletedUserContext = await _usercontextService.DeleteUserContextAsync(id);
                if (deletedUserContext == null)
                {
                    return NotFound();
                }
                return Ok(deletedUserContext);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
