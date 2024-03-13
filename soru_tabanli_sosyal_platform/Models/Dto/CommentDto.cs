using soru_tabanli_sosyal_platform.Entities;

namespace soru_tabanli_sosyal_platform.Models.Dto
{
    public class CommentDto
    {
        public int CommentsId { get; set; }
        public string Content { get; set; }
        //public int QuestionsId { get; set; }
        //public Questions Questions { get; set; }
    }
}
