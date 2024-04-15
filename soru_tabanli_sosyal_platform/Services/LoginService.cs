using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace soru_tabanli_sosyal_platform.Services
{
    public class LoginService
    {
        private readonly DataContext _context;

        public LoginService(DataContext context)
        {
            _context = context;
        }

        public bool AuthenticateUser(string username, string password)
        {
            // Kullanıcıyı veritabanında kontrol et
            var user = _context.Login.FirstOrDefault(u => u.Username == username && u.Password == password);
            return user != null;
        }

        public async Task<List<Login>> GetAllLoginAsync()
        {
            try
            {
                return await _context.Login.ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while getting login data.", ex);
            }
        }

        public async Task<Login> CreateLoginAsync(Login login)
        {
            try
            {
                _context.Login.Add(login);
                await _context.SaveChangesAsync();

                return login;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while creating login data.", ex);
            }
        }

        public async Task<Login> UpdateLoginAsync(int id, LoginDto loginDto)
        {
            try
            {
                var loginToUpdate = await _context.Login.FindAsync(id);
                if (loginToUpdate == null)
                {
                    return null;
                }

                loginToUpdate.Username = loginDto.Username;
                loginToUpdate.Password = loginDto.Password;

                await _context.SaveChangesAsync();

                return loginToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating login data.", ex);
            }
        }

        public async Task<Login> DeleteLoginAsync(int id)
        {
            try
            {
                var loginToDelete = await _context.Login.FindAsync(id);
                if (loginToDelete == null)
                {
                    return null;
                }

                _context.Login.Remove(loginToDelete);
                await _context.SaveChangesAsync();

                return loginToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting login data.", ex);
            }
        }
    }
}
