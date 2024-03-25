using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("comments")]
    public class Comments : BaseEntity
    {
        [Column("comments_id")]
        public int CommentsId { get; set; }
        [Column("content")]
        [MaxLength(100)]
        public string Content { get; set; }
        public int QuestionsId { get; set; }
        public Questions Questions { get; set; }
        public int UsersId { get; set; }
    }
}
