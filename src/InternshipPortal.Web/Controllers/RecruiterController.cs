using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Infrastructure.Data;

namespace InternshipPortal.Web.Controllers
{
    [Authorize(Roles = "Recruiter")]
    public class RecruiterController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly ICompanyRepository _companyRepository;
        private readonly IJobRepository _jobRepository;
        private readonly IApplicationRepository _applicationRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;
        private readonly INotificationRepository _notificationRepository;
        private readonly IActivityLogRepository _activityLogRepository;
        private readonly ApplicationDbContext _context;

        public RecruiterController(
            IDashboardService dashboardService,
            ICompanyRepository companyRepository,
            IJobRepository jobRepository,
            IApplicationRepository applicationRepository,
            ISkillRepository skillRepository,
            IFileService fileService,
            IEmailService emailService,
            INotificationRepository notificationRepository,
            IActivityLogRepository activityLogRepository,
            ApplicationDbContext context)
        {
            _dashboardService = dashboardService;
            _companyRepository = companyRepository;
            _jobRepository = jobRepository;
            _applicationRepository = applicationRepository;
            _skillRepository = skillRepository;
            _fileService = fileService;
            _emailService = emailService;
            _notificationRepository = notificationRepository;
            _activityLogRepository = activityLogRepository;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var dashboardData = await _dashboardService.GetRecruiterDashboardAsync(userId);

            if (dashboardData.Company == null)
            {
                return RedirectToAction(nameof(RegisterCompany));
            }

            return View(dashboardData);
        }

        [HttpGet]
        public async Task<IActionResult> RegisterCompany()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company != null) return RedirectToAction(nameof(Dashboard));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterCompany(CreateCompanyDto dto, IFormFile? logoFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var existing = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (existing != null) return RedirectToAction(nameof(Dashboard));

            if (!ModelState.IsValid) return View(dto);

            string? logoUrl = null;
            if (logoFile != null && logoFile.Length > 0)
            {
                using var stream = logoFile.OpenReadStream();
                logoUrl = await _fileService.UploadImageAsync(stream, logoFile.FileName, logoFile.ContentType);
            }

            var company = new Company
            {
                UserId = userId,
                Name = dto.Name,
                Description = dto.Description,
                Industry = dto.Industry,
                Website = dto.Website,
                Location = dto.Location,
                CompanySize = dto.CompanySize,
                FoundedYear = dto.FoundedYear,
                LogoUrl = logoUrl,
                IsApproved = false, // Must be approved by Admin
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _companyRepository.AddAsync(company);
            await _companyRepository.SaveChangesAsync();

            await _activityLogRepository.LogActivityAsync(userId, "RegisterCompany", $"Registered company: {company.Name}", "Company", company.Id);

            // Notify Admin
            var admins = await _context.UserRoles
                .Where(ur => ur.RoleId == _context.Roles.First(r => r.Name == "Admin").Id)
                .Select(ur => ur.UserId)
                .ToListAsync();

            foreach (var adminId in admins)
            {
                await _notificationRepository.AddAsync(new Notification
                {
                    UserId = adminId,
                    Title = "Pending Recruiter Approval",
                    Message = $"New recruiter company request: '{company.Name}' requires approval.",
                    Type = NotificationType.SystemAlert,
                    ActionUrl = "/Admin/Recruiters"
                });
            }

            TempData["SuccessMessage"] = "Company registered successfully! Please wait for admin approval.";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> EditCompany()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return NotFound();

            var dto = new CreateCompanyDto
            {
                Name = company.Name,
                Description = company.Description,
                Industry = company.Industry,
                Website = company.Website,
                Location = company.Location,
                CompanySize = company.CompanySize,
                FoundedYear = company.FoundedYear
            };

            ViewBag.Company = company;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCompany(CreateCompanyDto dto, IFormFile? logoFile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Company = company;
                return View(dto);
            }

            company.Name = dto.Name;
            company.Description = dto.Description;
            company.Industry = dto.Industry;
            company.Website = dto.Website;
            company.Location = dto.Location;
            company.CompanySize = dto.CompanySize;
            company.FoundedYear = dto.FoundedYear;
            company.UpdatedAt = DateTime.UtcNow;

            if (logoFile != null && logoFile.Length > 0)
            {
                using var stream = logoFile.OpenReadStream();
                var logoUrl = await _fileService.UploadImageAsync(stream, logoFile.FileName, logoFile.ContentType);
                if (!string.IsNullOrEmpty(company.LogoUrl))
                {
                    await _fileService.DeleteFileAsync(company.LogoUrl);
                }
                company.LogoUrl = logoUrl;
            }

            _companyRepository.Update(company);
            await _companyRepository.SaveChangesAsync();

            TempData["SuccessMessage"] = "Company profile updated successfully!";
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public async Task<IActionResult> PostJob()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return RedirectToAction(nameof(RegisterCompany));
            if (!company.IsApproved)
            {
                TempData["ErrorMessage"] = "Your company profile must be approved by an administrator before you can post jobs.";
                return RedirectToAction(nameof(Dashboard));
            }

            ViewBag.Skills = await _skillRepository.GetAllAsync();
            return View(new CreateJobDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostJob(CreateJobDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null || !company.IsApproved) return Unauthorized();

            if (!ModelState.IsValid)
            {
                ViewBag.Skills = await _skillRepository.GetAllAsync();
                return View(dto);
            }

            var job = new Job
            {
                CompanyId = company.Id,
                Title = dto.Title,
                Description = dto.Description,
                Requirements = dto.Requirements,
                Responsibilities = dto.Responsibilities,
                JobType = dto.JobType,
                Category = dto.Category,
                Location = dto.Location,
                IsRemote = dto.IsRemote,
                MinSalary = dto.MinSalary,
                MaxSalary = dto.MaxSalary,
                SalaryPeriod = dto.SalaryPeriod,
                ExperienceLevel = dto.ExperienceLevel,
                Duration = dto.Duration,
                ApplicationDeadline = dto.ApplicationDeadline,
                MaxApplicants = dto.MaxApplicants,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            if (dto.SkillIds != null)
            {
                foreach (var skillId in dto.SkillIds)
                {
                    job.JobSkills.Add(new JobSkill { SkillId = skillId });
                }
            }

            await _jobRepository.AddAsync(job);
            await _jobRepository.SaveChangesAsync();

            await _activityLogRepository.LogActivityAsync(userId, "PostJob", $"Posted job opportunity: {job.Title}", "Job", job.Id);

            TempData["SuccessMessage"] = "Job opportunity posted successfully!";
            return RedirectToAction(nameof(Jobs));
        }

        [HttpGet]
        public async Task<IActionResult> EditJob(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return NotFound();

            var job = await _jobRepository.GetJobWithDetailsAsync(id);
            if (job == null || job.CompanyId != company.Id) return Unauthorized();

            var dto = new CreateJobDto
            {
                Title = job.Title,
                Description = job.Description,
                Requirements = job.Requirements,
                Responsibilities = job.Responsibilities,
                JobType = job.JobType,
                Category = job.Category,
                Location = job.Location,
                IsRemote = job.IsRemote,
                MinSalary = job.MinSalary,
                MaxSalary = job.MaxSalary,
                SalaryPeriod = job.SalaryPeriod,
                ExperienceLevel = job.ExperienceLevel,
                Duration = job.Duration,
                ApplicationDeadline = job.ApplicationDeadline,
                MaxApplicants = job.MaxApplicants,
                SkillIds = job.JobSkills.Select(js => js.SkillId).ToList()
            };

            ViewBag.JobId = job.Id;
            ViewBag.Skills = await _skillRepository.GetAllAsync();
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, CreateJobDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return NotFound();

            var job = await _context.Jobs
                .Include(j => j.JobSkills)
                .FirstOrDefaultAsync(j => j.Id == id);
            
            if (job == null || job.CompanyId != company.Id) return Unauthorized();

            if (!ModelState.IsValid)
            {
                ViewBag.JobId = id;
                ViewBag.Skills = await _skillRepository.GetAllAsync();
                return View(dto);
            }

            job.Title = dto.Title;
            job.Description = dto.Description;
            job.Requirements = dto.Requirements;
            job.Responsibilities = dto.Responsibilities;
            job.JobType = dto.JobType;
            job.Category = dto.Category;
            job.Location = dto.Location;
            job.IsRemote = dto.IsRemote;
            job.MinSalary = dto.MinSalary;
            job.MaxSalary = dto.MaxSalary;
            job.SalaryPeriod = dto.SalaryPeriod;
            job.ExperienceLevel = dto.ExperienceLevel;
            job.Duration = dto.Duration;
            job.ApplicationDeadline = dto.ApplicationDeadline;
            job.MaxApplicants = dto.MaxApplicants;
            job.UpdatedAt = DateTime.UtcNow;

            // Update skills
            job.JobSkills.Clear();
            if (dto.SkillIds != null)
            {
                foreach (var skillId in dto.SkillIds)
                {
                    job.JobSkills.Add(new JobSkill { SkillId = skillId });
                }
            }

            _context.Update(job);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Job updated successfully!";
            return RedirectToAction(nameof(Jobs));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return NotFound();

            var job = await _jobRepository.GetByIdAsync(id);
            if (job == null || job.CompanyId != company.Id) return Unauthorized();

            // Soft delete
            job.IsActive = false;
            _jobRepository.Update(job);
            await _jobRepository.SaveChangesAsync();

            await _activityLogRepository.LogActivityAsync(userId, "DeleteJob", $"Deactivated job opportunity: {job.Title}", "Job", job.Id);

            return Json(new { success = true });
        }

        public async Task<IActionResult> Jobs()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return RedirectToAction(nameof(RegisterCompany));

            var jobs = await _jobRepository.GetJobsByCompanyAsync(company.Id);
            return View(jobs);
        }

        public async Task<IActionResult> Applicants(int? jobId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null) return RedirectToAction(nameof(RegisterCompany));

            var query = _context.Applications
                .Include(a => a.User).ThenInclude(u => u.StudentProfile)
                .Include(a => a.Job)
                .Where(a => a.Job.CompanyId == company.Id);

            if (jobId.HasValue)
            {
                query = query.Where(a => a.JobId == jobId.Value);
            }

            var apps = await query.OrderByDescending(a => a.AppliedAt).ToListAsync();
            
            ViewBag.CompanyJobs = company.Jobs;
            ViewBag.SelectedJobId = jobId;

            return View(apps);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateApplicationStatus(UpdateApplicationStatusDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            
            var application = await _applicationRepository.GetApplicationWithDetailsAsync(dto.ApplicationId);
            if (application == null) return NotFound();

            var company = await _companyRepository.GetCompanyByUserIdAsync(userId);
            if (company == null || application.Job.CompanyId != company.Id) return Unauthorized();

            application.Status = dto.Status;
            application.RecruiterNotes = dto.RecruiterNotes;
            application.ReviewedAt = DateTime.UtcNow;
            application.UpdatedAt = DateTime.UtcNow;

            _applicationRepository.Update(application);
            await _applicationRepository.SaveChangesAsync();

            // Create notification for Student
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = application.UserId,
                Title = "Application Status Updated",
                Message = $"Your application for '{application.Job.Title}' status changed to: {dto.Status}.",
                Type = NotificationType.ApplicationStatusChanged,
                ActionUrl = "/Student/Applications"
            });

            await _activityLogRepository.LogActivityAsync(
                userId, 
                "UpdateStatus", 
                $"Updated application status for user {application.UserId} on Job {application.JobId} to {dto.Status}", 
                "Application", 
                application.Id);

            // Send Email notification asynchronously (mocked service)
            var studentUser = await _context.Users.FindAsync(application.UserId);
            if (studentUser != null && !string.IsNullOrEmpty(studentUser.Email))
            {
                await _emailService.SendStatusUpdateAsync(studentUser.Email, application.Job.Title, dto.Status.ToString());
            }

            return Json(new { success = true });
        }
    }
}
