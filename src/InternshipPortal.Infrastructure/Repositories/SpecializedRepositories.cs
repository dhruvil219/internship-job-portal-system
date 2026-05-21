using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Infrastructure.Data;

namespace InternshipPortal.Infrastructure.Repositories
{
    /// <summary>
    /// Application repository with status tracking and analytics.
    /// </summary>
    public class ApplicationRepository : Repository<Application>, IApplicationRepository
    {
        public ApplicationRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Application?> GetApplicationWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(a => a.User)
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Application>> GetApplicationsByUserAsync(string userId)
        {
            return await _dbSet
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Application>> GetApplicationsByJobAsync(int jobId)
        {
            return await _dbSet
                .Include(a => a.User).ThenInclude(u => u.StudentProfile)
                .Where(a => a.JobId == jobId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();
        }

        public async Task<bool> HasUserAppliedAsync(string userId, int jobId)
        {
            return await _dbSet.AnyAsync(a => a.UserId == userId && a.JobId == jobId);
        }

        public async Task<Dictionary<ApplicationStatus, int>> GetStatusCountsAsync(
            string? userId = null, int? companyId = null)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrEmpty(userId))
                query = query.Where(a => a.UserId == userId);

            if (companyId.HasValue)
                query = query.Where(a => a.Job.CompanyId == companyId.Value);

            return await query
                .GroupBy(a => a.Status)
                .ToDictionaryAsync(g => g.Key, g => g.Count());
        }
    }

    /// <summary>
    /// Company repository with approval workflow.
    /// </summary>
    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        public CompanyRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Company?> GetCompanyWithJobsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.Jobs.Where(j => j.IsActive))
                    .ThenInclude(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Company?> GetCompanyByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(c => c.Jobs)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<IEnumerable<Company>> GetPendingCompaniesAsync()
        {
            return await _dbSet
                .Include(c => c.User)
                .Where(c => !c.IsApproved && c.IsActive)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Company>> GetApprovedCompaniesAsync()
        {
            return await _dbSet
                .Include(c => c.Jobs)
                .Where(c => c.IsApproved && c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
    }

    /// <summary>
    /// Student profile repository.
    /// </summary>
    public class StudentProfileRepository : Repository<StudentProfile>, IStudentProfileRepository
    {
        public StudentProfileRepository(ApplicationDbContext context) : base(context) { }

        public async Task<StudentProfile?> GetProfileByUserIdAsync(string userId)
        {
            return await _dbSet
                .Include(sp => sp.User)
                .Include(sp => sp.Resume)
                .FirstOrDefaultAsync(sp => sp.UserId == userId);
        }

        public async Task<StudentProfile?> GetProfileWithSkillsAsync(string userId)
        {
            return await _dbSet
                .Include(sp => sp.User)
                .Include(sp => sp.Resume)
                .Include(sp => sp.StudentSkills).ThenInclude(ss => ss.Skill)
                .FirstOrDefaultAsync(sp => sp.UserId == userId);
        }
    }

    /// <summary>
    /// Notification repository.
    /// </summary>
    public class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Notification>> GetUserNotificationsAsync(string userId, int count = 20)
        {
            return await _dbSet
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(string userId)
        {
            return await _dbSet.CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _dbSet.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var unread = await _dbSet
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();
            foreach (var n in unread)
            {
                n.IsRead = true;
                n.ReadAt = DateTime.UtcNow;
            }
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Saved jobs repository.
    /// </summary>
    public class SavedJobRepository : Repository<SavedJob>, ISavedJobRepository
    {
        public SavedJobRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<SavedJob>> GetSavedJobsByUserAsync(string userId)
        {
            return await _dbSet
                .Include(sj => sj.Job).ThenInclude(j => j.Company)
                .Include(sj => sj.Job).ThenInclude(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(sj => sj.UserId == userId)
                .OrderByDescending(sj => sj.SavedAt)
                .ToListAsync();
        }

        public async Task<bool> IsJobSavedAsync(string userId, int jobId)
        {
            return await _dbSet.AnyAsync(sj => sj.UserId == userId && sj.JobId == jobId);
        }

        public async Task ToggleSaveAsync(string userId, int jobId)
        {
            var existing = await _dbSet.FirstOrDefaultAsync(sj => sj.UserId == userId && sj.JobId == jobId);
            if (existing != null)
            {
                _dbSet.Remove(existing);
            }
            else
            {
                await _dbSet.AddAsync(new SavedJob { UserId = userId, JobId = jobId });
            }
            await _context.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Skill repository.
    /// </summary>
    public class SkillRepository : Repository<Skill>, ISkillRepository
    {
        public SkillRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Skill>> GetActiveSkillsAsync()
        {
            return await _dbSet.Where(s => s.IsActive).OrderBy(s => s.Name).ToListAsync();
        }

        public async Task<IEnumerable<Skill>> SearchSkillsAsync(string query)
        {
            return await _dbSet
                .Where(s => s.IsActive && s.Name.ToLower().Contains(query.ToLower()))
                .OrderBy(s => s.Name)
                .Take(10)
                .ToListAsync();
        }
    }

    /// <summary>
    /// Activity log repository.
    /// </summary>
    public class ActivityLogRepository : Repository<ActivityLog>, IActivityLogRepository
    {
        public ActivityLogRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<ActivityLog>> GetRecentLogsAsync(int count = 50)
        {
            return await _dbSet
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<ActivityLog>> GetUserLogsAsync(string userId, int count = 20)
        {
            return await _dbSet
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task LogActivityAsync(string userId, string action, string? description = null,
            string? entityType = null, int? entityId = null, string? ipAddress = null)
        {
            await _dbSet.AddAsync(new ActivityLog
            {
                UserId = userId,
                Action = action,
                Description = description,
                EntityType = entityType,
                EntityId = entityId,
                IpAddress = ipAddress
            });
            await _context.SaveChangesAsync();
        }
    }
}
