using Microsoft.EntityFrameworkCore;
using soru_tabanli_sosyal_platform.Entities;

namespace soru_tabanli_sosyal_platform.Data
{
    public class DataContext(IConfiguration configuration) : DbContext
    {
        private readonly  IConfiguration configuration = configuration;

        public DbSet<Comments> Comments { get; set; }
        public DbSet<Questions> Questions { get; set; }
        public DbSet<UserContext> UserContext { get; set; }
        public DbSet<Jobs> Jobs { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Login> Login { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(configuration.GetConnectionString("DataContext"));
        }
    }
}
