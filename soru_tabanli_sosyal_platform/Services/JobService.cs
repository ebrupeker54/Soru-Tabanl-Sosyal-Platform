using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Data;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;

namespace soru_tabanli_sosyal_platform.Services
{
    public class JobService
    {
        private readonly DataContext _context;

        public JobService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<Jobs>> GetAllJobsAsync()
        {
            try
            {
                return await _context.Jobs.ToListAsync();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Jobs> CreateJobAsync(Jobs job)
        {
            try
            {
                // job nesnesini veritabanına ekleyecek kod
                _context.Jobs.Add(job);
                await _context.SaveChangesAsync();

                return job;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public async Task<Jobs> UpdateJobAsync(int id, JobDto jobDto)
        {
            try
            {
                var jobToUpdate = await _context.Jobs.FindAsync(id);
                if (jobToUpdate == null)
                {
                    return null;
                }

                // JobDto'dan gelen verilerle jobu güncelle
                jobToUpdate.Name = jobDto.Name;

                await _context.SaveChangesAsync();

                return jobToUpdate;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while updating comment.", ex);
            }
        }

        public async Task<Jobs> DeleteJobAsync(int id)
        {
            try
            {
                var jobToDelete = await _context.Jobs.FindAsync(id);
                if (jobToDelete == null)
                {
                    return null;
                }

                _context.Jobs.Remove(jobToDelete);
                await _context.SaveChangesAsync();

                return jobToDelete;
            }
            catch (Exception ex)
            {
                throw new Exception("Error occurred while deleting comment.", ex);
            }
        }
    }
}

