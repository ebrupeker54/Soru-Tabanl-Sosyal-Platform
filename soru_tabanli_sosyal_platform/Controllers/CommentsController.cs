using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
using soru_tabanli_sosyal_platform.Models.Dto;
using soru_tabanli_sosyal_platform.Services;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase 
    {
        private readonly CommentService _commentService;
        public CommentsController(CommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpGet]
        
        public async Task<IActionResult> GetAllComments()
        {
            try
            {
                var comments = await _commentService.GetAllCommentsAsync();
                return Ok(comments);
            }
            catch (Exception ex) 
            { 
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("Create")]
        public  async Task<IActionResult> CreateComment([FromBody] CommentDto commentDto)
        {
            try
            {
                var comments = new Comments
                {
                    Content = commentDto.Content,
           
                };
                var createdComment = await _commentService.CreateCommentAsync(comments);
                return Ok(createdComment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            
        }

        [HttpPut("Update")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] CommentDto commentDto)
        {
            try
            {
                var updatedComment = await _commentService.UpdateCommentAsync(id, commentDto);
                if (updatedComment == null)
                {
                    return NotFound();
                }
                return Ok(updatedComment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("Delete")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            try
            {
                var deletedComment = await _commentService.DeleteCommentAsync(id);
                if (deletedComment == null)
                {
                    return NotFound();
                }
                return Ok(deletedComment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
