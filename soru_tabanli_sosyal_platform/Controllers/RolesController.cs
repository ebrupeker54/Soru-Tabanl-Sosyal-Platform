using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Services;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RoleService _roleService;
        public RolesController(RoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllRoles()
        {
            try
            {
                var roles = await _roleService.GetAllRolesAsync();
                return Ok(roles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateRole([FromBody] RoleDto roleDto)
        {
            try
            {
                var roles = new Roles
                {
                    Name = roleDto.Name,
                };
                var createdRoles = await _roleService.CreateRoleAsync(roles);
                return Ok(createdRoles);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] RoleDto roleDto)
        {
            try
            {
                var updatedRole = await _roleService.UpdateRoleAsync(id, roleDto);
                if (updatedRole == null)
                {
                    return NotFound();
                }
                return Ok(updatedRole);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            try
            {
                var deletedRole = await _roleService.DeleteRoleAsync(id);
                if (deletedRole == null)
                {
                    return NotFound();
                }
                return Ok(deletedRole);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}

