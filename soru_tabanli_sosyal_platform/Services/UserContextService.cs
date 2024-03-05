using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;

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
    }
}
