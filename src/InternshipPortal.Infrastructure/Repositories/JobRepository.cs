using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Infrastructure.Data;

namespace InternshipPortal.Infrastructure.Repositories
{
    /// <summary>
    /// Job repository with advanced search, filtering, and pagination.
    /// </summary>
    public class JobRepository : Repository<Job>, IJobRepository
    {
        public JobRepository(ApplicationDbContext context) : base(context) { }

        public async Task<PaginatedResult<Job>> GetJobsAsync(JobFilterDto filter)
        {
            var query = _dbSet
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(j => j.IsActive && j.Company.IsApproved)
                .AsQueryable();

            // Search by title or description
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.ToLower();
                query = query.Where(j =>
                    j.Title.ToLower().Contains(search) ||
                    j.Description.ToLower().Contains(search) ||
                    j.Company.Name.ToLower().Contains(search));
            }

            // Filter by job type
            if (filter.JobType.HasValue)
                query = query.Where(j => j.JobType == filter.JobType.Value);

            // Filter by category
            if (!string.IsNullOrWhiteSpace(filter.Category))
                query = query.Where(j => j.Category == filter.Category);

            // Filter by location
            if (!string.IsNullOrWhiteSpace(filter.Location))
                query = query.Where(j => j.Location != null && j.Location.ToLower().Contains(filter.Location.ToLower()));

            // Filter by remote
            if (filter.IsRemote.HasValue)
                query = query.Where(j => j.IsRemote == filter.IsRemote.Value);

            // Filter by experience level
            if (!string.IsNullOrWhiteSpace(filter.ExperienceLevel))
                query = query.Where(j => j.ExperienceLevel == filter.ExperienceLevel);

            // Filter by salary range
            if (filter.MinSalary.HasValue)
                query = query.Where(j => j.MaxSalary >= filter.MinSalary.Value);
            if (filter.MaxSalary.HasValue)
                query = query.Where(j => j.MinSalary <= filter.MaxSalary.Value);

            // Filter by skills
            if (filter.SkillIds != null && filter.SkillIds.Any())
                query = query.Where(j => j.JobSkills.Any(js => filter.SkillIds.Contains(js.SkillId)));

            // Get total count before pagination
            var totalCount = await query.CountAsync();

            // Sorting
            query = filter.SortBy?.ToLower() switch
            {
                "title" => filter.SortDescending ? query.OrderByDescending(j => j.Title) : query.OrderBy(j => j.Title),
                "salary" => filter.SortDescending ? query.OrderByDescending(j => j.MaxSalary) : query.OrderBy(j => j.MinSalary),
                "views" => filter.SortDescending ? query.OrderByDescending(j => j.ViewCount) : query.OrderBy(j => j.ViewCount),
                _ => filter.SortDescending ? query.OrderByDescending(j => j.CreatedAt) : query.OrderBy(j => j.CreatedAt)
            };

            // Pagination
            var items = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            return new PaginatedResult<Job>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
        }

        public async Task<Job?> GetJobWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Include(j => j.Applications)
                .FirstOrDefaultAsync(j => j.Id == id);
        }

        public async Task<IEnumerable<Job>> GetJobsByCompanyAsync(int companyId)
        {
            return await _dbSet
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Include(j => j.Applications)
                .Where(j => j.CompanyId == companyId)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetFeaturedJobsAsync(int count = 6)
        {
            return await _dbSet
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(j => j.IsActive && j.IsFeatured && j.Company.IsApproved)
                .OrderByDescending(j => j.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Job>> GetRecentJobsAsync(int count = 10)
        {
            return await _dbSet
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(j => j.IsActive && j.Company.IsApproved)
                .OrderByDescending(j => j.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task IncrementViewCountAsync(int jobId)
        {
            var job = await _dbSet.FindAsync(jobId);
            if (job != null)
            {
                job.ViewCount++;
                await _context.SaveChangesAsync();
            }
        }
    }
}
