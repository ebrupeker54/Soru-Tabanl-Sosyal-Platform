using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("questions")]
    public class Questions : BaseEntity
    {
        [Column("questions_id")]
        public int QuestionsId { get; set; }
        [Column("content")]
        [MaxLength(100)]
        public string Content { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime EndDate { get; set; }
        public bool IsExpired { get; set; }

    }
}
