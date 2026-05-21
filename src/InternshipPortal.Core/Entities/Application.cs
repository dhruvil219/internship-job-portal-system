using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InternshipPortal.Core.Enums;

namespace InternshipPortal.Core.Entities
{
    /// <summary>
    /// Tracks a student's application to a specific job posting.
    /// </summary>
    public class Application
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int JobId { get; set; }

        [MaxLength(2000)]
        public string? CoverLetter { get; set; }

        [MaxLength(500)]
        public string? ResumeUrl { get; set; }

        public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;

        [MaxLength(1000)]
        public string? RecruiterNotes { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } = null!;

        [ForeignKey("JobId")]
        public Job Job { get; set; } = null!;
    }
}
