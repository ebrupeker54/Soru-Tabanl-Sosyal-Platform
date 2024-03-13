using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;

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
                // Burada question nesnesini veritabanına ekleyecek kodu yazın
                _context.Questions.Add(question);
                await _context.SaveChangesAsync();

                return question;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Questions> UpdateQuestionAsync(int id, QuestionDto questionDto)
        {
            try
            {
                var questionToUpdate = await _context.Questions.FindAsync(id);
                if (questionToUpdate == null)
                {
                    return null;
                }

                // QuestionDto'dan gelen verilerle soruyu güncelle
                questionToUpdate.Content = questionDto.Content;
                questionToUpdate.StartDate = questionDto.StartDate;
                questionToUpdate.EndDate = questionDto.EndDate;
                questionToUpdate.IsExpired = questionDto.IsExpired;

                await _context.SaveChangesAsync();

                return questionToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating comment.", ex);
            }
        }

        public async Task<Questions> DeleteQuestionAsync(int id)
        {
            try
            {
                var questionToDelete = await _context.Questions.FindAsync(id);
                if (questionToDelete == null)
                {
                    return null;
                }

                _context.Questions.Remove(questionToDelete);
                await _context.SaveChangesAsync();

                return questionToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting comment.", ex);
            }
        }
    }
}

