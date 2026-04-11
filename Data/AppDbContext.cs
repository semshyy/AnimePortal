using AnimePortal.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AnimePortal.Data
{
    public class AppDbContext:IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options ): base(options)
        {
            
        }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<Anime> Animes { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Hero> Heroes { get; set; }
        public DbSet<AnimeCategory> AnimeCategories { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Favorite> Favorites{ get; set; }
        public DbSet<AnimeImage> AnimeImages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Episode və Comment arasındakı əlaqəni tənzimləyirik
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Episode)           // Hər şərhin bir seriyası var
                .WithMany(e => e.Comments)        // Hər seriyanın çoxlu şərhi ola bilər
                .HasForeignKey(c => c.EpisodeId)  // Xarici açar (Foreign Key)
                .OnDelete(DeleteBehavior.Cascade); // Seriya silinəndə şərhlər də silinsin
        }


    }
}
