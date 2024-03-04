using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;

namespace soru_tabanli_sosyal_platform.Services
{
    public class QuestionService
    {
        private readonly DataContext _context;

        public QuestionService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Questions>> GetAllQuestionsAsync()
        {
            try
            {
                return await _context.Questions.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Questions> CreateQuestionAsync(Questions question)
        {
            try
            {
                // Burada comment nesnesini veritabanına ekleyecek kodu yazın
                _context.Questions.Add(question);
                await _context.SaveChangesAsync();

                return question;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
