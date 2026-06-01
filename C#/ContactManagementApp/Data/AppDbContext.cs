using ContactManagementApp.WebUI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContactManagementApp.WebUI.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Contact> Contacts => Set<Contact>();
        public DbSet<Interaction> Interactions => Set<Interaction>();
        public DbSet<FollowUp> FollowUps => Set<FollowUp>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Contact>(entity =>
            {
                entity.HasOne(c => c.Creator)
                      .WithMany(u => u.CreatedContacts)
                      .HasForeignKey(c => c.CreatedBy)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Interaction>(entity =>
            {
                entity.HasOne(i => i.Contact)
                      .WithMany(c => c.Interactions)
                      .HasForeignKey(i => i.ContactId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.User)
                      .WithMany(u => u.Interactions)
                      .HasForeignKey(i => i.UserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<FollowUp>(entity =>
            {
                entity.HasOne(f => f.Contact)
                      .WithMany(c => c.FollowUps)
                      .HasForeignKey(f => f.ContactId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.AssignedUser)
                      .WithMany(u => u.AssignedFollowUps)
                      .HasForeignKey(f => f.AssignedTo)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}