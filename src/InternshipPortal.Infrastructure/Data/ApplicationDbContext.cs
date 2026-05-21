using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.Entities;

namespace InternshipPortal.Infrastructure.Data
{
    /// <summary>
    /// Main database context combining Identity tables with portal entities.
    /// Configures all relationships, indexes, and constraints.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // Entity DbSets
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Application> Applications { get; set; }
        public DbSet<Resume> Resumes { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<JobSkill> JobSkills { get; set; }
        public DbSet<StudentSkill> StudentSkills { get; set; }
        public DbSet<SavedJob> SavedJobs { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ===== ApplicationUser =====
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
                entity.HasIndex(e => e.Email);
            });

            // ===== StudentProfile: One-to-One with User =====
            builder.Entity<StudentProfile>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasOne(e => e.User)
                    .WithOne(u => u.StudentProfile)
                    .HasForeignKey<StudentProfile>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Company: One-to-One with User =====
            builder.Entity<Company>(entity =>
            {
                entity.HasIndex(e => e.UserId).IsUnique();
                entity.HasOne(e => e.User)
                    .WithOne(u => u.Company)
                    .HasForeignKey<Company>(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.Name);
                entity.HasIndex(e => e.IsApproved);
            });

            // ===== Job =====
            builder.Entity<Job>(entity =>
            {
                entity.HasOne(e => e.Company)
                    .WithMany(c => c.Jobs)
                    .HasForeignKey(e => e.CompanyId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.Title);
                entity.HasIndex(e => e.JobType);
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.Location);
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.CreatedAt);
            });

            // ===== Application =====
            builder.Entity<Application>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Applications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Job)
                    .WithMany(j => j.Applications)
                    .HasForeignKey(e => e.JobId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Prevent duplicate applications
                entity.HasIndex(e => new { e.UserId, e.JobId }).IsUnique();
            });

            // ===== Resume: One-to-One with StudentProfile =====
            builder.Entity<Resume>(entity =>
            {
                entity.HasIndex(e => e.StudentProfileId).IsUnique();
                entity.HasOne(e => e.StudentProfile)
                    .WithOne(sp => sp.Resume)
                    .HasForeignKey<Resume>(e => e.StudentProfileId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== Skill =====
            builder.Entity<Skill>(entity =>
            {
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // ===== JobSkill: Many-to-Many join =====
            builder.Entity<JobSkill>(entity =>
            {
                entity.HasKey(e => new { e.JobId, e.SkillId });
                entity.HasOne(e => e.Job)
                    .WithMany(j => j.JobSkills)
                    .HasForeignKey(e => e.JobId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Skill)
                    .WithMany(s => s.JobSkills)
                    .HasForeignKey(e => e.SkillId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== StudentSkill: Many-to-Many join =====
            builder.Entity<StudentSkill>(entity =>
            {
                entity.HasKey(e => new { e.StudentProfileId, e.SkillId });
                entity.HasOne(e => e.StudentProfile)
                    .WithMany(sp => sp.StudentSkills)
                    .HasForeignKey(e => e.StudentProfileId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Skill)
                    .WithMany(s => s.StudentSkills)
                    .HasForeignKey(e => e.SkillId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===== SavedJob =====
            builder.Entity<SavedJob>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany(u => u.SavedJobs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.Job)
                    .WithMany(j => j.SavedJobs)
                    .HasForeignKey(e => e.JobId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.UserId, e.JobId }).IsUnique();
            });

            // ===== Notification =====
            builder.Entity<Notification>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => new { e.UserId, e.IsRead });
                entity.HasIndex(e => e.CreatedAt);
            });

            // ===== ActivityLog =====
            builder.Entity<ActivityLog>(entity =>
            {
                entity.HasOne(e => e.User)
                    .WithMany(u => u.ActivityLogs)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasIndex(e => e.CreatedAt);
            });
        }
    }
}
