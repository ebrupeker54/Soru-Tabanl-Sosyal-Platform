using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;

namespace soru_tabanli_sosyal_platform.Services
{
    public class UserContextService
    {
        private readonly DataContext _context;

        public UserContextService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<UserContext>> GetAllUserContextAsync()
        {
            try
            {
                return await _context.UserContext.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<UserContext> CreateUserContextAsync(UserContext usercontext)
        {
            try
            {
                // Burada usercontext nesnesini veritabanına ekleyecek kodu yazın
                _context.UserContext.Add(usercontext);
                await _context.SaveChangesAsync();

                return usercontext;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<UserContext> UpdateUserContextAsync(int id, UserContextDto usercontextDto)
        {
            try
            {
                var usercontextToUpdate = await _context.UserContext.FindAsync(id);
                if (usercontextToUpdate == null)
                {
                    return null;
                }

                // UserContextDto'dan gelen verilerle kullanıcı içeriğini güncelle
                usercontextToUpdate.Image = usercontextDto.Image;
                usercontextToUpdate.name = usercontextDto.name;
                usercontextToUpdate.surname = usercontextDto.surname;
                usercontextToUpdate.resume = usercontextDto.resume;

                await _context.SaveChangesAsync();

                return usercontextToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating comment.", ex);
            }
        }

        public async Task<UserContext> DeleteUserContextAsync(int id)
        {
            try
            {
                var usercontextToDelete = await _context.UserContext.FindAsync(id);
                if (usercontextToDelete == null)
                {
                    return null;
                }

                _context.UserContext.Remove(usercontextToDelete);
                await _context.SaveChangesAsync();

                return usercontextToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting comment.", ex);
            }
        }
    }
}
