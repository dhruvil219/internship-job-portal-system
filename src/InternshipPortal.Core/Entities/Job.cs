using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InternshipPortal.Core.Enums;

namespace InternshipPortal.Core.Entities
{
    /// <summary>
    /// Job or internship posting created by a recruiter/company.
    /// Supports filtering by type, category, location, and skills.
    /// </summary>
    public class Job
    {
        [Key]
        public int Id { get; set; }

        public int CompanyId { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(5000)]
        public string Description { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Requirements { get; set; }

        [MaxLength(2000)]
        public string? Responsibilities { get; set; }

        [Required]
        public JobType JobType { get; set; } = JobType.Internship;

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        public bool IsRemote { get; set; } = false;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinSalary { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaxSalary { get; set; }

        [MaxLength(50)]
        public string? SalaryPeriod { get; set; } // per month, per year, per hour

        [MaxLength(50)]
        public string? ExperienceLevel { get; set; } // Entry, Mid, Senior

        public int? Duration { get; set; } // Duration in months (for internships)

        public DateTime? ApplicationDeadline { get; set; }

        public int MaxApplicants { get; set; } = 0; // 0 = unlimited

        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;

        public int ViewCount { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("CompanyId")]
        public Company Company { get; set; } = null!;
        public ICollection<Application> Applications { get; set; } = new List<Application>();
        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<SavedJob> SavedJobs { get; set; } = new List<SavedJob>();
    }
}
