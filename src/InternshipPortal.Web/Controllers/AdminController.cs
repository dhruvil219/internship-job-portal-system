using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Infrastructure.Data;
using System.Security.Claims;

namespace InternshipPortal.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IActivityLogRepository _activityLogRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            IDashboardService dashboardService,
            ICompanyRepository companyRepository,
            IJobRepository jobRepository,
            IActivityLogRepository activityLogRepository,
            INotificationRepository notificationRepository,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _dashboardService = dashboardService;
            _companyRepository = companyRepository;
            _jobRepository = jobRepository;
            _activityLogRepository = activityLogRepository;
            _notificationRepository = notificationRepository;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var data = await _dashboardService.GetAdminDashboardAsync();
            return View(data);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDtos.Add(new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    FullName = user.FullName,
                    Email = user.Email ?? "",
                    Role = roles.FirstOrDefault() ?? "None",
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                });
            }

            return View(userDtos);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleUserStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (user.Id == currentUserId)
            {
                return BadRequest("You cannot disable your own admin account.");
            }

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            var action = user.IsActive ? "ActivateUser" : "DeactivateUser";
            await _activityLogRepository.LogActivityAsync(currentUserId, action, $"{action} user: {user.Email}", "User", 0);

            return Json(new { success = true, isActive = user.IsActive });
        }

        public async Task<IActionResult> Recruiters()
        {
            var recruiters = await _context.Companies
                .Include(c => c.User)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
            return View(recruiters);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveRecruiter(int id, bool approve)
        {
            var company = await _companyRepository.GetByIdAsync(id);
            if (company == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            company.IsApproved = approve;
            company.UpdatedAt = DateTime.UtcNow;
            _companyRepository.Update(company);
            await _companyRepository.SaveChangesAsync();

            var action = approve ? "ApproveRecruiter" : "RejectRecruiter";
            await _activityLogRepository.LogActivityAsync(currentUserId, action, $"Approved status of recruiter {company.Name} to {approve}", "Company", company.Id);

            // Create notification for Recruiter
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = company.UserId,
                Title = approve ? "Company Approved!" : "Company Approval Rejected",
                Message = approve 
                    ? "Congratulations! Your recruiter company profile has been approved. You can now post jobs."
                    : "Unfortunately, your recruiter profile registration request was rejected.",
                Type = approve ? NotificationType.RecruiterApproved : NotificationType.RecruiterRejected,
                ActionUrl = "/Recruiter/Dashboard"
            });

            return Json(new { success = true });
        }

        public async Task<IActionResult> Jobs()
        {
            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();
            return View(jobs);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleJobStatus(int id)
        {
            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null) return NotFound();

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            job.IsActive = !job.IsActive;
            _jobRepository.Update(job);
            await _jobRepository.SaveChangesAsync();

            var action = job.IsActive ? "ActivateJob" : "DeactivateJob";
            await _activityLogRepository.LogActivityAsync(currentUserId, action, $"{action} job: {job.Title}", "Job", job.Id);

            return Json(new { success = true, isActive = job.IsActive });
        }

        public async Task<IActionResult> ActivityLogs()
        {
            var logs = await _activityLogRepository.GetRecentLogsAsync(100);
            return View(logs);
        }
    }
}
