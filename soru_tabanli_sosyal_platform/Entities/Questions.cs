using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("quesitons")]
    public class Questions
    {
        [Column("quesitons_id")]
        public int QuestionsId { get; set; }
        [Column("content")]
        [MaxLength(100)]
        public string Content { get; set; }
        public DateTime StarDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsExpired { get; set; }
    }
    
}
