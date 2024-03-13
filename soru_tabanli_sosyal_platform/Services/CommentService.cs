using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Data;
using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Models.Dto;

namespace soru_tabanli_sosyal_platform.Services
{
    public class CommentService
    {

        private readonly DataContext _context;

        public CommentService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Comments>> GetAllCommentsAsync()
        {
            try
            {
                return await _context.Comments.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Comments> CreateCommentAsync(Comments comment)
        {
            try
            {
                // Burada comment nesnesini veritabanına ekleyecek kodu yazın
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();

                return comment;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Comments> UpdateCommentAsync(int id, CommentDto commentDto)
        {
            try
            {
                var commentToUpdate = await _context.Comments.FindAsync(id);
                if (commentToUpdate == null)
                {
                    return null;
                }

                // CommentDto'dan gelen verilerle yorumu güncelle
                commentToUpdate.Content = commentDto.Content;

                await _context.SaveChangesAsync();

                return commentToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating comment.", ex);
            }
        }

        public async Task<Comments> DeleteCommentAsync(int id)
        {
            try
            {
                var commentToDelete = await _context.Comments.FindAsync(id);
                if (commentToDelete == null)
                {
                    return null;
                }

                _context.Comments.Remove(commentToDelete);
                await _context.SaveChangesAsync();

                return commentToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting comment.", ex);
            }
        }
    }
}
