using System.ComponentModel.DataAnnotations;
using soru_tabanli_sosyal_platform.Enums;

namespace soru_tabanli_sosyal_platform.Models
{
    public class RegistrationRequest
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string Password { get; set; }

        public Role Role { get; set; }
    }
}
