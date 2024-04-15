using System.ComponentModel.DataAnnotations.Schema;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("login")]
    public class Login : BaseEntity
    {
        [Column("login_id")]
        public int LoginId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
