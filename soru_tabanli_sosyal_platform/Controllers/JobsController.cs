using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Services;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobsController : ControllerBase
    {
        private readonly JobService _jobService;
        public JobsController(JobService jobService)
        {
            _jobService = jobService;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllJobs()
        {
            try
            {
                var jobs = await _jobService.GetAllJobsAsync();
                return Ok(jobs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateJob([FromBody] JobDto jobDto)
        {
            try
            {
                var jobs = new Jobs
                {
                    Name = jobDto.Name,
                };
                var createdJobs = await _jobService.CreateJobAsync(jobs);
                return Ok(createdJobs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateJob(int id, [FromBody] JobDto jobDto)
        {
            try
            {
                var updatedJob = await _jobService.UpdateJobAsync(id, jobDto);
                if (updatedJob == null)
                {
                    return NotFound();
                }
                return Ok(updatedJob);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            try
            {
                var deletedJob = await _jobService.DeleteJobAsync(id);
                if (deletedJob == null)
                {
                    return NotFound();
                }
                return Ok(deletedJob);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

    }
}

