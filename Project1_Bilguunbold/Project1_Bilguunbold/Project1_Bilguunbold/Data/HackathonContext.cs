using Microsoft.EntityFrameworkCore;
using Project1_Bilguunbold.Models;

namespace Project1_Bilguunbold.Data
{
    public class HackathonContext : DbContext
    {
        public HackathonContext(DbContextOptions<HackathonContext> options) : base(options)
        {
        }
        public DbSet<Member> Members { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Challenge> Challenges { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Member>()
                .HasOne(m => m.Region)
                .WithMany(r => r.Members)
                .HasForeignKey(m => m.RegionID)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Member>()
                .HasOne(m => m.Challenge)
                .WithMany(c => c.Members)
                .HasForeignKey(m => m.ChallengeID)
                .OnDelete(DeleteBehavior.Restrict);

            //unique constraint for MemberCode
            modelBuilder.Entity<Member>()
                .HasIndex(m => m.MemberCode)
                .IsUnique();
            //for region and challenge code
            modelBuilder.Entity<Region>()
                .HasIndex(r => r.Code)
                .IsUnique();
            modelBuilder.Entity<Challenge>()
                .HasIndex(c => c.Code)
                .IsUnique();
        }
        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            OnBeforeSaving();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void OnBeforeSaving()
        {
            var entries = ChangeTracker.Entries();

            foreach (var entry in entries)
            {
                if (entry.Entity is IAuditable trackable)
                {
                    var now = DateTime.UtcNow;

                    switch (entry.State)
                    {
                        case EntityState.Modified:
                            trackable.UpdatedOn = now;
                            trackable.UpdatedBy = "System";
                            break;

                        case EntityState.Added:
                            trackable.CreatedOn = now;
                            trackable.CreatedBy = "Seed Data";
                            trackable.UpdatedOn = now;
                            trackable.UpdatedBy = "Seed Data";
                            break;
                    }
                }
            }
        }
        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            OnBeforeSaving();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }
    }
}
