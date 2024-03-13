using System.ComponentModel.DataAnnotations.Schema;

namespace soru_tabanli_sosyal_platform.Entities
{
    [Table("roles")]
    public class Roles : BaseEntity
    {
        [Column("roles_id")]
        public int RolesId { get; set; }
        public string Name { get; set; }
    }
}
