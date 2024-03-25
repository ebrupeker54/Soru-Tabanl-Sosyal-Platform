using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("usercontext")]
    public class UserContext : BaseEntity
    {
        [Column("usercontext_id")]
        public int UserContextId { get; set; }
        public string Image { get; set; }
        [Column("name")]
        [MaxLength(50)]
        public string name { get; set; }
        [Column("surname")]
        [MaxLength(50)]
        public string surname { get; set; }
        public string resume { get; set; }
        public int JobsId { get; set; }
        public int UsersId { get; set; }
     }

}
