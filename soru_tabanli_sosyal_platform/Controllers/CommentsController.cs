using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;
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

        }

        [HttpGet]
        public ActionResult<List<Comments>> GetAllComments()
        {
            var comments = new List<Comments>
            {
                new Comments
                {
                    CommentsId = 5,
                    Content = "yorum ekkliyorum şu an",
                }
            };
            return Ok(comments);
        }

        [HttpPost]
        public  async ActionResult<> CreateComment()
        {
            var res = await _commentService.CreateComment(model);
            return Ok(res);
        }
    }
}
