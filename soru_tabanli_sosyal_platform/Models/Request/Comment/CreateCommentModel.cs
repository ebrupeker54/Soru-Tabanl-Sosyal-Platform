using soru_tabanli_sosyal_platform.Entities;
using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Models.Request.Comment;

public class CreateCommentModel
{
    public int CommentsId { get; set; }
    [Required]
    public string Content { get; set; }
    public int QuestionsId { get; set; }
    public Questions Questions { get; set; }
}
