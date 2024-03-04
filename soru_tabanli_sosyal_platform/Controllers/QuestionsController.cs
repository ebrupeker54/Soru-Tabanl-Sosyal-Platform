using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Services;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase 
    {
        private readonly QuestionService _questionService;
        public QuestionsController(QuestionService questionService)
        {
            _questionService = questionService;
        }

        [HttpGet]

        public async Task<IActionResult> GetAllQuestion()
        {
            try
            {
                var question = await _questionService.GetAllQuestionsAsync();
                return Ok(question);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create")]
        public async Task<IActionResult> CreateQuestion([FromBody] QuestionDto questionDto)
        {
            try
            {
                var questions = new Questions
                {
                    Content = questionDto.Content,
                    StarDate = questionDto.StartDate,
                    EndDate = questionDto.EndDate,
                    IsExpired = questionDto.IsExpired,

                };
                var createdQuestion = await _questionService.CreateQuestionAsync(questions);
                return Ok(createdQuestion);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
    }
}
