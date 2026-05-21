using InternshipPortal.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace InternshipPortal.Core.DTOs
{
    // ==================== AUTH DTOs ====================

    public class LoginDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class RegisterDto
    {
        [Required(ErrorMessage = "First name is required")]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Role is required")]
        public string Role { get; set; } = "Student";
    }

    public class ForgotPasswordDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordDto
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class AuthResponseDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
    }

    // ==================== JOB DTOs ====================

    public class JobDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? Requirements { get; set; }
        public string? Responsibilities { get; set; }
        public JobType JobType { get; set; }
        public string? Category { get; set; }
        public string? Location { get; set; }
        public bool IsRemote { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string? SalaryPeriod { get; set; }
        public string? ExperienceLevel { get; set; }
        public int? Duration { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int MaxApplicants { get; set; }
        public bool IsFeatured { get; set; }
        public List<int> SkillIds { get; set; } = new();

        // Display fields
        public string? CompanyName { get; set; }
        public string? CompanyLogo { get; set; }
        public int ApplicationCount { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
        public bool IsSaved { get; set; }
        public bool HasApplied { get; set; }
        public List<string> Skills { get; set; } = new();
    }

    public class CreateJobDto
    {
        [Required(ErrorMessage = "Job title is required")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MaxLength(5000)]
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

        public bool IsRemote { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string? SalaryPeriod { get; set; }
        public string? ExperienceLevel { get; set; }
        public int? Duration { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int MaxApplicants { get; set; }
        public List<int> SkillIds { get; set; } = new();
    }

    public class JobFilterDto
    {
        public string? Search { get; set; }
        public JobType? JobType { get; set; }
        public string? Category { get; set; }
        public string? Location { get; set; }
        public bool? IsRemote { get; set; }
        public string? ExperienceLevel { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public List<int>? SkillIds { get; set; }
        public string? SortBy { get; set; } = "CreatedAt";
        public bool SortDescending { get; set; } = true;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
    }

    // ==================== APPLICATION DTOs ====================

    public class ApplicationDto
    {
        public int Id { get; set; }
        public int JobId { get; set; }
        public string? JobTitle { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyLogo { get; set; }
        public string? ApplicantName { get; set; }
        public string? ApplicantEmail { get; set; }
        public string? CoverLetter { get; set; }
        public string? ResumeUrl { get; set; }
        public ApplicationStatus Status { get; set; }
        public string? RecruiterNotes { get; set; }
        public DateTime AppliedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }

    public class ApplyJobDto
    {
        public int JobId { get; set; }

        [MaxLength(2000)]
        public string? CoverLetter { get; set; }
    }

    public class UpdateApplicationStatusDto
    {
        public int ApplicationId { get; set; }
        public ApplicationStatus Status { get; set; }
        public string? RecruiterNotes { get; set; }
    }

    // ==================== COMPANY DTOs ====================

    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Industry { get; set; }
        public string? Website { get; set; }
        public string? LogoUrl { get; set; }
        public string? Location { get; set; }
        public string? CompanySize { get; set; }
        public string? FoundedYear { get; set; }
        public bool IsApproved { get; set; }
        public int JobCount { get; set; }
        public string? RecruiterName { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCompanyDto
    {
        [Required(ErrorMessage = "Company name is required")]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(100)]
        public string? Industry { get; set; }

        [MaxLength(500)]
        public string? Website { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(50)]
        public string? CompanySize { get; set; }

        [MaxLength(100)]
        public string? FoundedYear { get; set; }
    }

    // ==================== STUDENT PROFILE DTOs ====================

    public class StudentProfileDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public string? Headline { get; set; }
        public string? Bio { get; set; }
        public string? University { get; set; }
        public string? Degree { get; set; }
        public string? FieldOfStudy { get; set; }
        public int? GraduationYear { get; set; }
        public decimal? CGPA { get; set; }
        public string? Location { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GitHubUrl { get; set; }
        public string? PortfolioUrl { get; set; }
        public string? ResumeFileName { get; set; }
        public List<string> Skills { get; set; } = new();
        public int ApplicationCount { get; set; }
    }

    public class UpdateStudentProfileDto
    {
        [MaxLength(200)]
        public string? Headline { get; set; }

        [MaxLength(2000)]
        public string? Bio { get; set; }

        [MaxLength(200)]
        public string? University { get; set; }

        [MaxLength(100)]
        public string? Degree { get; set; }

        [MaxLength(100)]
        public string? FieldOfStudy { get; set; }

        public int? GraduationYear { get; set; }
        public decimal? CGPA { get; set; }

        [MaxLength(200)]
        public string? Location { get; set; }

        [MaxLength(500)]
        public string? LinkedInUrl { get; set; }

        [MaxLength(500)]
        public string? GitHubUrl { get; set; }

        [MaxLength(500)]
        public string? PortfolioUrl { get; set; }

        public List<int> SkillIds { get; set; } = new();
    }

    // ==================== DASHBOARD DTOs ====================

    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalRecruiters { get; set; }
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalApplications { get; set; }
        public int PendingCompanyApprovals { get; set; }
        public int TotalCompanies { get; set; }
        public List<ActivityLogDto> RecentActivity { get; set; } = new();
        public Dictionary<string, int> ApplicationsByStatus { get; set; } = new();
        public Dictionary<string, int> JobsByMonth { get; set; } = new();
    }

    public class RecruiterDashboardDto
    {
        public int TotalJobs { get; set; }
        public int ActiveJobs { get; set; }
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int ShortlistedApplications { get; set; }
        public int TotalViews { get; set; }
        public CompanyDto? Company { get; set; }
        public List<JobDto> RecentJobs { get; set; } = new();
        public Dictionary<string, int> ApplicationsByStatus { get; set; } = new();
    }

    public class StudentDashboardDto
    {
        public int TotalApplications { get; set; }
        public int PendingApplications { get; set; }
        public int ShortlistedApplications { get; set; }
        public int AcceptedApplications { get; set; }
        public int SavedJobsCount { get; set; }
        public StudentProfileDto? Profile { get; set; }
        public List<ApplicationDto> RecentApplications { get; set; } = new();
        public List<JobDto> RecommendedJobs { get; set; } = new();
    }

    // ==================== UTILITY DTOs ====================

    public class PaginatedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }

    public class ActivityLogDto
    {
        public string UserName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public List<string>? Errors { get; set; }

        public static ApiResponse<T> Ok(T data, string? message = null)
            => new() { Success = true, Data = data, Message = message };

        public static ApiResponse<T> Fail(string message, List<string>? errors = null)
            => new() { Success = false, Message = message, Errors = errors };
    }

    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
    }
}
