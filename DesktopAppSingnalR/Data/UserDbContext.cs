using Microsoft.EntityFrameworkCore;
using DesktopAppSingnalR.Models;

namespace DesktopAppSingnalR.Data
{
    public class UserDbContext : DbContext
    {
        public DbSet<UserModel> Users { get; set; }
        public DbSet<ChatMessage> Messages { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=cadigence;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }
    }
}
