using soru_tabanli_sosyal_platform.Entities;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Models.Request.UserContext
{
    public class CreateUserContextModel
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
    }
}
