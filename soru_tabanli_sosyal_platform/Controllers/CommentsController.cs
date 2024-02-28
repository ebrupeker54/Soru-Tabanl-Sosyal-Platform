using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        [HttpGet]
        public ActionResult<List<Comments>> GetAllComments()
        {
            var comments = new List<Comments>
            {
                new Comments
                {
                    CommentsId = 1,
                    Content = "yorum ekkliyorum şu an",
                }
            };
            return Ok(comments);
        }
    }
}
