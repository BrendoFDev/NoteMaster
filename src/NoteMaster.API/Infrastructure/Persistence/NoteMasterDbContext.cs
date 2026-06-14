using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Infrastructure.Entities;

namespace NoteMaster.API.Infrastructure.Persistence
{
    public class NoteMasterDbContext : DbContext
    {
        public NoteMasterDbContext(DbContextOptions<NoteMasterDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Movimentation> Movimentations => Set<Movimentation>();
        public DbSet<Tag> Tags => Set<Tag>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.HasIndex(u => u.Email).IsUnique();
                entity.Property(u => u.Name).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Email).IsRequired().HasMaxLength(150);
            });

            modelBuilder.Entity<Note>(entity =>
            {
                entity.HasKey(n => n.Id);
                entity.Property(n => n.Title).IsRequired().HasMaxLength(200);
                entity.Property(n => n.Payload).IsRequired();

                entity.HasOne(n => n.Tag)
                      .WithMany(t => t.Notes)
                      .HasForeignKey(n => n.TagId)
                      .IsRequired(false);

                entity.HasOne(n => n.User)
                      .WithMany(u => u.Notes)
                      .HasForeignKey(n => n.UserId);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
            });
        }
    }
}
