using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipPortal.Core.Entities
{
    /// <summary>
    /// Stores uploaded resume metadata for a student.
    /// </summary>
    public class Resume
    {
        [Key]
        public int Id { get; set; }

        public int StudentProfileId { get; set; }

        [Required, MaxLength(200)]
        public string FileName { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [MaxLength(50)]
        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        [ForeignKey("StudentProfileId")]
        public StudentProfile StudentProfile { get; set; } = null!;
    }
}
