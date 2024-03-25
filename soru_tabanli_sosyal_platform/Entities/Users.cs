using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("users")]
    public class Users : BaseEntity
    {
        [Column("users_id")]
        public int UsersId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int RolesId { get; set; }
    }
}
