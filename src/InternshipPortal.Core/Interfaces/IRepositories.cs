using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;

namespace InternshipPortal.Core.Interfaces
{
    /// <summary>
    /// Job-specific repository with search, filter, and pagination.
    /// </summary>
    public interface IJobRepository : IRepository<Job>
    {
        Task<PaginatedResult<Job>> GetJobsAsync(JobFilterDto filter);
        Task<Job?> GetJobWithDetailsAsync(int id);
        Task<IEnumerable<Job>> GetJobsByCompanyAsync(int companyId);
        Task<IEnumerable<Job>> GetFeaturedJobsAsync(int count = 6);
        Task<IEnumerable<Job>> GetRecentJobsAsync(int count = 10);
        Task IncrementViewCountAsync(int jobId);
    }

    /// <summary>
    /// Application-specific repository operations.
    /// </summary>
    public interface IApplicationRepository : IRepository<Application>
    {
        Task<Application?> GetApplicationWithDetailsAsync(int id);
        Task<IEnumerable<Application>> GetApplicationsByUserAsync(string userId);
        Task<IEnumerable<Application>> GetApplicationsByJobAsync(int jobId);
        Task<bool> HasUserAppliedAsync(string userId, int jobId);
        Task<Dictionary<ApplicationStatus, int>> GetStatusCountsAsync(string? userId = null, int? companyId = null);
    }

    /// <summary>
    /// Company-specific repository operations.
    /// </summary>
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<Company?> GetCompanyWithJobsAsync(int id);
        Task<Company?> GetCompanyByUserIdAsync(string userId);
        Task<IEnumerable<Company>> GetPendingCompaniesAsync();
        Task<IEnumerable<Company>> GetApprovedCompaniesAsync();
    }

    /// <summary>
    /// Student profile repository operations.
    /// </summary>
    public interface IStudentProfileRepository : IRepository<StudentProfile>
    {
        Task<StudentProfile?> GetProfileByUserIdAsync(string userId);
        Task<StudentProfile?> GetProfileWithSkillsAsync(string userId);
    }

    /// <summary>
    /// Notification repository operations.
    /// </summary>
    public interface INotificationRepository : IRepository<Notification>
    {
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, int count = 20);
        Task<int> GetUnreadCountAsync(string userId);
        Task MarkAsReadAsync(int notificationId);
        Task MarkAllAsReadAsync(string userId);
    }

    /// <summary>
    /// Saved jobs repository operations.
    /// </summary>
    public interface ISavedJobRepository : IRepository<SavedJob>
    {
        Task<IEnumerable<SavedJob>> GetSavedJobsByUserAsync(string userId);
        Task<bool> IsJobSavedAsync(string userId, int jobId);
        Task ToggleSaveAsync(string userId, int jobId);
    }

    /// <summary>
    /// Skill repository operations.
    /// </summary>
    public interface ISkillRepository : IRepository<Skill>
    {
        Task<IEnumerable<Skill>> GetActiveSkillsAsync();
        Task<IEnumerable<Skill>> SearchSkillsAsync(string query);
    }

    /// <summary>
    /// Activity log repository operations.
    /// </summary>
    public interface IActivityLogRepository : IRepository<ActivityLog>
    {
        Task<IEnumerable<ActivityLog>> GetRecentLogsAsync(int count = 50);
        Task<IEnumerable<ActivityLog>> GetUserLogsAsync(string userId, int count = 20);
        Task LogActivityAsync(string userId, string action, string? description = null,
            string? entityType = null, int? entityId = null, string? ipAddress = null);
    }
}
