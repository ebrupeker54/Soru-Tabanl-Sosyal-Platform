using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Models.Comments
{
    public class CommentModel
    {
        public int CommentsId { get; set; }
        [Required]
        public string Content { get; set; }
    }
}
