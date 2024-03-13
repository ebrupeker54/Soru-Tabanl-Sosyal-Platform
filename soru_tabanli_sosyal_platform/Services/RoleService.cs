using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;

namespace soru_tabanli_sosyal_platform.Services
{
    public class RoleService
    {
        private readonly DataContext _context;

        public RoleService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Roles>> GetAllRolesAsync()
        {
            try
            {
                return await _context.Roles.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Roles> CreateRoleAsync(Roles role)
        {
            try
            {
                // role nesnesini veritabanına ekleyecek kodu 
                _context.Roles.Add(role);
                await _context.SaveChangesAsync();

                return role;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Roles> UpdateRoleAsync(int id, RoleDto roleDto)
        {
            try
            {
                var roleToUpdate = await _context.Roles.FindAsync(id);
                if (roleToUpdate == null)
                {
                    return null;
                }

                // RoleDto'dan gelen verilerle rolü güncelle
                roleToUpdate.Name = roleDto.Name;

                await _context.SaveChangesAsync();

                return roleToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating comment.", ex);
            }
        }

        public async Task<Roles> DeleteRoleAsync(int id)
        {
            try
            {
                var roleToDelete = await _context.Roles.FindAsync(id);
                if (roleToDelete == null)
                {
                    return null;
                }

                _context.Roles.Remove(roleToDelete);
                await _context.SaveChangesAsync();

                return roleToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting comment.", ex);
            }
        }
    }
}

