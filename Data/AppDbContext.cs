using Microsoft.EntityFrameworkCore;
using ChessApi.Models;

namespace ChessApi.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }       
        public DbSet<Users> Users { get; set; }
        public DbSet<Tournaments> Tournaments { get; set; }
        public DbSet<Parties> Parties { get; set; }
        public DbSet<Formats> Formats { get; set; }
        public DbSet<Models.Results> Results { get; set; }
        public DbSet<ApplicationForParticipations> ApplicationForParticipations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=./data/ChessTournaments.db");
        }
    }
}
