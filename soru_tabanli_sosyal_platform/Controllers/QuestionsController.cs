using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using soru_tabanli_sosyal_platform.Entities;

namespace soru_tabanli_sosyal_platform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController : ControllerBase 
    {
        [HttpGet]
        public ActionResult<List<Questions>> GetAllQuestions()
        {
            var questions = new List<Questions>
            {
                new Questions
                {
                    QuestionsId = 1,
                    Content = "soru eklendi",
                    StarDate = DateTime.Now,
                    //EndDate = 2024-03-24
                }
            };
                return Ok(questions);
            }
        
    }
}
