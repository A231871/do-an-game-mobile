using Microsoft.EntityFrameworkCore;
using GameApp.Core.Models;

namespace GameApp.Data
{
    public class GameAppDbContext : DbContext
    {
        public GameAppDbContext(DbContextOptions<GameAppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<GameScore> GameScores { get; set; }
        public DbSet<PuzzleGameScore> PuzzleGameScores { get; set; } // New
        public DbSet<Friendship> Friendships { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<GameScore>(entity =>
            {
                entity.HasOne(gs => gs.User)
                      .WithMany(u => u.GameScores)
                      .HasForeignKey(gs => gs.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // New configuration for PuzzleGameScore
            modelBuilder.Entity<PuzzleGameScore>(entity =>
            {
                entity.HasOne(pg => pg.GameScore)
                      .WithOne(gs => gs.PuzzleDetails)
                      .HasForeignKey<PuzzleGameScore>(pg => pg.GameScoreId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Friendship>(entity =>
            {
                entity.HasOne(f => f.Requester)
                      .WithMany(u => u.SentFriendRequests)
                      .HasForeignKey(f => f.RequesterId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(f => f.Receiver)
                      .WithMany(u => u.ReceivedFriendRequests)
                      .HasForeignKey(f => f.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasOne(m => m.Sender)
                      .WithMany(u => u.SentMessages)
                      .HasForeignKey(m => m.SenderId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(m => m.Receiver)
                      .WithMany(u => u.ReceivedMessages)
                      .HasForeignKey(m => m.ReceiverId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}