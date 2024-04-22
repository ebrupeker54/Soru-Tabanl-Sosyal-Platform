using Microsoft.AspNetCore.Identity;
using soru_tabanli_sosyal_platform.Enums;

namespace soru_tabanli_sosyal_platform.Models
{
    public class ApplicationUser : IdentityUser
    {
        public Role Role { get; set; }
    }
}
