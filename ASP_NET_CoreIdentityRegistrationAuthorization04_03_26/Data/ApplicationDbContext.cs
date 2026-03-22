using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models;

namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<GradeEntry> GradeEntries => Set<GradeEntry>();
        public DbSet<UserPost> UserPosts => Set<UserPost>();
        public DbSet<FriendRequest> FriendRequests => Set<FriendRequest>();
        public DbSet<Friendship> Friendships => Set<Friendship>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Note>(entity =>
            {
                entity.Property(n => n.Title).HasMaxLength(150).IsRequired();
                entity.Property(n => n.Content).HasMaxLength(4000);
                entity.HasOne(n => n.User)
                    .WithMany(u => u.Notes)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<BlogPost>(entity =>
            {
                entity.Property(p => p.Title).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Description).HasMaxLength(4000).IsRequired();
                entity.HasOne(p => p.Author)
                    .WithMany(u => u.BlogPosts)
                    .HasForeignKey(p => p.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Subject>(entity =>
            {
                entity.Property(s => s.Name).HasMaxLength(120).IsRequired();
            });

            builder.Entity<GradeEntry>(entity =>
            {
                entity.Property(g => g.GradedByEmail).HasMaxLength(256).IsRequired();
                entity.Property(g => g.Comment).HasMaxLength(500);

                entity.HasOne(g => g.Student)
                    .WithMany(u => u.GradeEntries)
                    .HasForeignKey(g => g.StudentId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(g => g.Subject)
                    .WithMany(s => s.GradeEntries)
                    .HasForeignKey(g => g.SubjectId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<UserPost>(entity =>
            {
                entity.Property(p => p.Title).HasMaxLength(200).IsRequired();
                entity.Property(p => p.Content).HasMaxLength(8000);
                entity.HasOne(p => p.Author)
                    .WithMany(u => u.UserPosts)
                    .HasForeignKey(p => p.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<FriendRequest>(entity =>
            {
                entity.HasOne(fr => fr.Requester)
                    .WithMany(u => u.SentFriendRequests)
                    .HasForeignKey(fr => fr.RequesterId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(fr => fr.Addressee)
                    .WithMany(u => u.ReceivedFriendRequests)
                    .HasForeignKey(fr => fr.AddresseeId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Friendship>(entity =>
            {
                entity.HasOne(f => f.User)
                    .WithMany(u => u.Friendships)
                    .HasForeignKey(f => f.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Friend)
                    .WithMany(u => u.FriendOf)
                    .HasForeignKey(f => f.FriendUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(f => new { f.UserId, f.FriendUserId }).IsUnique();
            });
        }
    }
}
