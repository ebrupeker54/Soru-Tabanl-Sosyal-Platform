using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Models.Request.User;
using System.Text.RegularExpressions;

namespace soru_tabanli_sosyal_platform.Services
{
    public class UserService
    {
        private readonly DataContext _context;

        public UserService(DataContext context)
        {
            _context = context;
        }
        public async Task<List<Users>> GetAllUsersAsync()
        {
            try
            {
                return await _context.Users.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Users> CreateUserAsync(Users user)
        {
            try
            {
                // user nesnesini veritabanına ekleyecek kod
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return user;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Users> UpdateUserAsync(int id, UserDto userDto)
        {
            try
            {
                var userToUpdate = await _context.Users.FindAsync(id);
                if (userToUpdate == null)
                {
                    return null;
                }

                // UserDto'dan gelen verilerle kullanıcıları güncelle
                userToUpdate.UserName = userDto.UserName;
                userToUpdate.Password = userDto.Password;

                await _context.SaveChangesAsync();

                return userToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating comment.", ex);
            }
        }

        public async Task<Users> DeleteUserAsync(int id)
        {
            try
            {
                var userToDelete = await _context.Users.FindAsync(id);
                if (userToDelete == null)
                {
                    return null;
                }

                _context.Users.Remove(userToDelete);
                await _context.SaveChangesAsync();

                return userToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting comment.", ex);
            }
        }

        private bool IsValidPassword(string password)
        {
            // Add your password validation logic here
            // For example, minimum length and complexity requirements
            if (password.Length < 8)
                return false;

            // Check for at least one uppercase letter, one lowercase letter, and one digit
            if (!Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
                return false;

            return true;
        }
    }
}

