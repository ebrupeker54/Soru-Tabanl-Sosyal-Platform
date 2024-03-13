namespace soru_tabanli_sosyal_platform.Models.Request.User
{
    public class CreateUserModel
    {
        public int UsersId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
    }
}
