using Microsoft.EntityFrameworkCore;
using TestTask.Data.EntityModels;

namespace TestTask.Data
{
    public class MainDbContext : DbContext
    {
        public MainDbContext(DbContextOptions<MainDbContext> options)
            : base(options)
        {            
        }

        public DbSet<eJournal> Journals { get; set; }
        public DbSet<eTree> Trees { get; set; }
        public DbSet<eNode> Nodes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<eNode>().HasOne(p => p.Tree);
        }
    }
}
