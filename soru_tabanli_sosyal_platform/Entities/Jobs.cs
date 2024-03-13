using System.ComponentModel.DataAnnotations.Schema;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("jobs")]
    public class Jobs : BaseEntity
    {
        [Column("jobs_id")]
        public int JobsId { get; set; }
        public string Name { get; set; }
    }
}
