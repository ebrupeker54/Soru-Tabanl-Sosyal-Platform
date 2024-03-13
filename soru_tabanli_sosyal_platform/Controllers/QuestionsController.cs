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

        public async Task<IActionResult> GetAllQuestions()
        {
            try
            {
                var questions = await _questionService.GetAllQuestionsAsync();
                return Ok(questions);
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
                    StartDate = questionDto.StartDate,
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
        [HttpPut("Update")]
        public async Task<IActionResult> UpdateQuestion(int id, [FromBody] QuestionDto questionDto)
        {
            try
            {
                var updatedQuestion = await _questionService.UpdateQuestionAsync(id, questionDto);
                if (updatedQuestion == null)
                {
                    return NotFound();
                }
                return Ok(updatedQuestion);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteQuestion(int id)
        {
            try
            {
                var deletedQuestion = await _questionService.DeleteQuestionAsync(id);
                if (deletedQuestion == null)
                {
                    return NotFound();
                }
                return Ok(deletedQuestion);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
