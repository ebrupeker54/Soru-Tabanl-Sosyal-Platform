using System.ComponentModel.DataAnnotations;

namespace soru_tabanli_sosyal_platform.Models.Request.Login
{
    public class CreateLoginModel
    {
        public int LoginId { get; set; }
        [Required]
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
