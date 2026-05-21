using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Infrastructure.Data;

namespace InternshipPortal.Infrastructure.Services
{
    /// <summary>
    /// Generates dashboard analytics data for Admin, Recruiter, and Student roles.
    /// </summary>
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<AdminDashboardDto> GetAdminDashboardAsync()
        {
            var totalUsers = await _context.Users.CountAsync();
            var students = await _userManager.GetUsersInRoleAsync("Student");
            var recruiters = await _userManager.GetUsersInRoleAsync("Recruiter");

            var dashboard = new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                TotalStudents = students.Count,
                TotalRecruiters = recruiters.Count,
                TotalJobs = await _context.Jobs.CountAsync(),
                ActiveJobs = await _context.Jobs.CountAsync(j => j.IsActive),
                TotalApplications = await _context.Applications.CountAsync(),
                PendingCompanyApprovals = await _context.Companies.CountAsync(c => !c.IsApproved && c.IsActive),
                TotalCompanies = await _context.Companies.CountAsync(c => c.IsApproved),
            };

            // Application status distribution
            var statusCounts = await _context.Applications
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key.ToString(), Count = g.Count() })
                .ToListAsync();
            dashboard.ApplicationsByStatus = statusCounts.ToDictionary(x => x.Status, x => x.Count);

            // Jobs posted per month (last 6 months)
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var jobsByMonthGrouped = await _context.Jobs
                .Where(j => j.CreatedAt >= sixMonthsAgo)
                .GroupBy(j => new { j.CreatedAt.Year, j.CreatedAt.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                .ToListAsync();

            var jobsByMonth = jobsByMonthGrouped
                .Select(x => new { Month = $"{x.Year}-{x.Month:D2}", Count = x.Count })
                .OrderBy(x => x.Month)
                .ToList();

            dashboard.JobsByMonth = jobsByMonth.ToDictionary(x => x.Month, x => x.Count);

            // Recent activity
            var logs = await _context.ActivityLogs
                .Include(a => a.User)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .Select(a => new ActivityLogDto
                {
                    UserName = a.User.FirstName + " " + a.User.LastName,
                    Action = a.Action,
                    Description = a.Description,
                    CreatedAt = a.CreatedAt
                })
                .ToListAsync();
            dashboard.RecentActivity = logs;

            return dashboard;
        }

        public async Task<RecruiterDashboardDto> GetRecruiterDashboardAsync(string userId)
        {
            var company = await _context.Companies
                .Include(c => c.Jobs)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (company == null)
            {
                return new RecruiterDashboardDto
                {
                    Company = null,
                    TotalJobs = 0
                };
            }

            var jobIds = company.Jobs.Select(j => j.Id).ToList();
            var applications = await _context.Applications
                .Where(a => jobIds.Contains(a.JobId))
                .ToListAsync();

            var dashboard = new RecruiterDashboardDto
            {
                TotalJobs = company.Jobs.Count,
                ActiveJobs = company.Jobs.Count(j => j.IsActive),
                TotalApplications = applications.Count,
                PendingApplications = applications.Count(a => a.Status == ApplicationStatus.Pending),
                ShortlistedApplications = applications.Count(a => a.Status == ApplicationStatus.Shortlisted),
                TotalViews = company.Jobs.Sum(j => j.ViewCount),
                Company = new CompanyDto
                {
                    Id = company.Id,
                    Name = company.Name,
                    Description = company.Description,
                    Industry = company.Industry,
                    Location = company.Location,
                    LogoUrl = company.LogoUrl,
                    IsApproved = company.IsApproved,
                    JobCount = company.Jobs.Count
                }
            };

            // Status distribution
            dashboard.ApplicationsByStatus = applications
                .GroupBy(a => a.Status)
                .ToDictionary(g => g.Key.ToString(), g => g.Count());

            // Recent jobs
            dashboard.RecentJobs = company.Jobs
                .OrderByDescending(j => j.CreatedAt)
                .Take(5)
                .Select(j => new JobDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    JobType = j.JobType,
                    Location = j.Location,
                    IsActive = j.IsActive,
                    ApplicationCount = applications.Count(a => a.JobId == j.Id),
                    ViewCount = j.ViewCount,
                    CreatedAt = j.CreatedAt
                })
                .ToList();

            return dashboard;
        }

        public async Task<StudentDashboardDto> GetStudentDashboardAsync(string userId)
        {
            var applications = await _context.Applications
                .Include(a => a.Job).ThenInclude(j => j.Company)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            var profile = await _context.StudentProfiles
                .Include(sp => sp.User)
                .Include(sp => sp.Resume)
                .Include(sp => sp.StudentSkills).ThenInclude(ss => ss.Skill)
                .FirstOrDefaultAsync(sp => sp.UserId == userId);

            var savedCount = await _context.SavedJobs.CountAsync(sj => sj.UserId == userId);

            var dashboard = new StudentDashboardDto
            {
                TotalApplications = applications.Count,
                PendingApplications = applications.Count(a => a.Status == ApplicationStatus.Pending),
                ShortlistedApplications = applications.Count(a => a.Status == ApplicationStatus.Shortlisted),
                AcceptedApplications = applications.Count(a => a.Status == ApplicationStatus.Accepted),
                SavedJobsCount = savedCount
            };

            // Profile info
            if (profile != null)
            {
                dashboard.Profile = new StudentProfileDto
                {
                    Id = profile.Id,
                    UserId = profile.UserId,
                    FullName = profile.User.FullName,
                    Email = profile.User.Email,
                    Headline = profile.Headline,
                    University = profile.University,
                    ResumeFileName = profile.Resume?.FileName,
                    Skills = profile.StudentSkills.Select(ss => ss.Skill.Name).ToList(),
                    ApplicationCount = applications.Count
                };
            }

            // Recent applications
            dashboard.RecentApplications = applications.Take(5).Select(a => new ApplicationDto
            {
                Id = a.Id,
                JobId = a.JobId,
                JobTitle = a.Job.Title,
                CompanyName = a.Job.Company.Name,
                CompanyLogo = a.Job.Company.LogoUrl,
                Status = a.Status,
                AppliedAt = a.AppliedAt
            }).ToList();

            // Recommended jobs (latest active jobs)
            dashboard.RecommendedJobs = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.JobSkills).ThenInclude(js => js.Skill)
                .Where(j => j.IsActive && j.Company.IsApproved &&
                    !applications.Select(a => a.JobId).Contains(j.Id))
                .OrderByDescending(j => j.CreatedAt)
                .Take(4)
                .Select(j => new JobDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    CompanyName = j.Company.Name,
                    CompanyLogo = j.Company.LogoUrl,
                    JobType = j.JobType,
                    Location = j.Location,
                    IsRemote = j.IsRemote,
                    MinSalary = j.MinSalary,
                    MaxSalary = j.MaxSalary,
                    SalaryPeriod = j.SalaryPeriod,
                    CreatedAt = j.CreatedAt,
                    Skills = j.JobSkills.Select(js => js.Skill.Name).ToList()
                })
                .ToListAsync();

            return dashboard;
        }
    }
}
