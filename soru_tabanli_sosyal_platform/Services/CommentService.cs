using soru_tabanli_sosyal_platform.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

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
    }
}
