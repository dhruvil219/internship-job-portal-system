using System.ComponentModel.DataAnnotations;

namespace InternshipPortal.Core.Entities
{
    /// <summary>
    /// Master skill entity used for tagging jobs and student profiles.
    /// </summary>
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? Category { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<JobSkill> JobSkills { get; set; } = new List<JobSkill>();
        public ICollection<StudentSkill> StudentSkills { get; set; } = new List<StudentSkill>();
    }

    /// <summary>
    /// Many-to-many join: Job ↔ Skill
    /// </summary>
    public class JobSkill
    {
        public int JobId { get; set; }
        public int SkillId { get; set; }

        public Job Job { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }

    /// <summary>
    /// Many-to-many join: StudentProfile ↔ Skill
    /// </summary>
    public class StudentSkill
    {
        public int StudentProfileId { get; set; }
        public int SkillId { get; set; }

        [MaxLength(50)]
        public string? ProficiencyLevel { get; set; } // Beginner, Intermediate, Advanced

        public StudentProfile StudentProfile { get; set; } = null!;
        public Skill Skill { get; set; } = null!;
    }
}
