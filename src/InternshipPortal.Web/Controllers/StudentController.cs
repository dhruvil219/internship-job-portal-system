using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Infrastructure.Data;

namespace InternshipPortal.Web.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly IStudentProfileRepository _studentProfileRepository;
        private readonly ISavedJobRepository _savedJobRepository;
        private readonly IApplicationRepository _applicationRepository;
        private readonly IJobRepository _jobRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly IFileService _fileService;
        private readonly IEmailService _emailService;
        private readonly IActivityLogRepository _activityLogRepository;
        private readonly INotificationRepository _notificationRepository;
        private readonly ApplicationDbContext _context;

        public StudentController(
            IDashboardService dashboardService,
            IStudentProfileRepository studentProfileRepository,
            ISavedJobRepository savedJobRepository,
            IApplicationRepository applicationRepository,
            IJobRepository jobRepository,
            ISkillRepository skillRepository,
            IFileService fileService,
            IEmailService emailService,
            IActivityLogRepository activityLogRepository,
            INotificationRepository notificationRepository,
            ApplicationDbContext context)
        {
            _dashboardService = dashboardService;
            _studentProfileRepository = studentProfileRepository;
            _savedJobRepository = savedJobRepository;
            _applicationRepository = applicationRepository;
            _jobRepository = jobRepository;
            _skillRepository = skillRepository;
            _fileService = fileService;
            _emailService = emailService;
            _activityLogRepository = activityLogRepository;
            _notificationRepository = notificationRepository;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var dashboardData = await _dashboardService.GetStudentDashboardAsync(userId);
            return View(dashboardData);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _studentProfileRepository.GetProfileWithSkillsAsync(userId);
            
            if (profile == null)
            {
                // Create a blank profile if not exists
                profile = new StudentProfile
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _studentProfileRepository.AddAsync(profile);
                await _studentProfileRepository.SaveChangesAsync();
                
                // Fetch again with navigation
                profile = await _studentProfileRepository.GetProfileWithSkillsAsync(userId);
            }

            var allSkills = await _skillRepository.GetAllAsync();
            ViewBag.AllSkills = allSkills;

            var dto = new UpdateStudentProfileDto
            {
                Headline = profile!.Headline,
                Bio = profile.Bio,
                University = profile.University,
                Degree = profile.Degree,
                FieldOfStudy = profile.FieldOfStudy,
                GraduationYear = profile.GraduationYear,
                CGPA = profile.CGPA,
                Location = profile.Location,
                LinkedInUrl = profile.LinkedInUrl,
                GitHubUrl = profile.GitHubUrl,
                PortfolioUrl = profile.PortfolioUrl,
                SkillIds = profile.StudentSkills.Select(ss => ss.SkillId).ToList()
            };

            ViewBag.Profile = profile;
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(UpdateStudentProfileDto dto, IFormFile? resumeFile, IFormFile? profilePicture)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _studentProfileRepository.GetProfileWithSkillsAsync(userId);

            if (profile == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.AllSkills = await _skillRepository.GetAllAsync();
                ViewBag.Profile = profile;
                return View(dto);
            }

            profile.Headline = dto.Headline;
            profile.Bio = dto.Bio;
            profile.University = dto.University;
            profile.Degree = dto.Degree;
            profile.FieldOfStudy = dto.FieldOfStudy;
            profile.GraduationYear = dto.GraduationYear;
            profile.CGPA = dto.CGPA;
            profile.Location = dto.Location;
            profile.LinkedInUrl = dto.LinkedInUrl;
            profile.GitHubUrl = dto.GitHubUrl;
            profile.PortfolioUrl = dto.PortfolioUrl;
            profile.UpdatedAt = DateTime.UtcNow;

            // Handle Profile Picture
            if (profilePicture != null && profilePicture.Length > 0)
            {
                using var stream = profilePicture.OpenReadStream();
                var imgUrl = await _fileService.UploadImageAsync(stream, profilePicture.FileName, profilePicture.ContentType);
                
                var user = profile.User;
                if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
                {
                    await _fileService.DeleteFileAsync(user.ProfilePictureUrl);
                }
                user.ProfilePictureUrl = imgUrl;
                _context.Update(user);
            }

            // Handle Resume upload
            if (resumeFile != null && resumeFile.Length > 0)
            {
                using var stream = resumeFile.OpenReadStream();
                var resumePath = await _fileService.UploadResumeAsync(stream, resumeFile.FileName, resumeFile.ContentType);

                if (profile.Resume != null)
                {
                    await _fileService.DeleteFileAsync(profile.Resume.FilePath);
                    profile.Resume.FileName = resumeFile.FileName;
                    profile.Resume.FilePath = resumePath;
                    profile.Resume.FileSize = resumeFile.Length;
                    profile.Resume.UploadedAt = DateTime.UtcNow;
                    profile.Resume.ContentType = resumeFile.ContentType;
                }
                else
                {
                    profile.Resume = new Resume
                    {
                        FileName = resumeFile.FileName,
                        FilePath = resumePath,
                        FileSize = resumeFile.Length,
                        ContentType = resumeFile.ContentType,
                        UploadedAt = DateTime.UtcNow
                    };
                }
            }

            // Handle Skills
            profile.StudentSkills.Clear();
            if (dto.SkillIds != null)
            {
                foreach (var skillId in dto.SkillIds)
                {
                    profile.StudentSkills.Add(new StudentSkill
                    {
                        StudentProfileId = profile.Id,
                        SkillId = skillId,
                        ProficiencyLevel = "Intermediate"
                    });
                }
            }

            _studentProfileRepository.Update(profile);
            await _studentProfileRepository.SaveChangesAsync();

            await _activityLogRepository.LogActivityAsync(userId, "UpdateProfile", "Updated student profile");

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction(nameof(Profile));
        }

        [HttpPost]
        public async Task<IActionResult> Apply(ApplyJobDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var profile = await _studentProfileRepository.GetProfileByUserIdAsync(userId);
            
            if (profile == null || profile.Resume == null)
            {
                TempData["ErrorMessage"] = "You must upload a resume in your profile before applying for jobs.";
                return RedirectToAction("Details", "Jobs", new { id = dto.JobId });
            }

            var job = await _jobRepository.GetJobWithDetailsAsync(dto.JobId);
            if (job == null || !job.IsActive) return NotFound();

            if (await _applicationRepository.HasUserAppliedAsync(userId, dto.JobId))
            {
                TempData["ErrorMessage"] = "You have already applied for this opportunity.";
                return RedirectToAction("Details", "Jobs", new { id = dto.JobId });
            }

            var application = new Application
            {
                UserId = userId,
                JobId = dto.JobId,
                CoverLetter = dto.CoverLetter,
                ResumeUrl = profile.Resume.FilePath,
                Status = ApplicationStatus.Pending,
                AppliedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _applicationRepository.AddAsync(application);
            await _applicationRepository.SaveChangesAsync();

            // Create notification for student
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = userId,
                Title = "Application Submitted",
                Message = $"Your application for '{job.Title}' at {job.Company.Name} has been submitted successfully.",
                Type = NotificationType.ApplicationSubmitted,
                ActionUrl = "/Student/Applications"
            });

            // Create notification for Recruiter
            await _notificationRepository.AddAsync(new Notification
            {
                UserId = job.Company.UserId,
                Title = "New Job Application",
                Message = $"{User.Identity!.Name} applied for your job posting: '{job.Title}'.",
                Type = NotificationType.NewJobPosted,
                ActionUrl = $"/Recruiter/Applicants?jobId={job.Id}"
            });

            await _activityLogRepository.LogActivityAsync(userId, "ApplyJob", $"Applied for job: {job.Title}", "Job", job.Id);
            await _emailService.SendApplicationConfirmationAsync(User.FindFirstValue(ClaimTypes.Email)!, job.Title, job.Company.Name);

            TempData["SuccessMessage"] = "Application submitted successfully!";
            return RedirectToAction(nameof(Applications));
        }

        public async Task<IActionResult> Applications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var apps = await _applicationRepository.GetApplicationsByUserAsync(userId);
            return View(apps);
        }

        public async Task<IActionResult> SavedJobs()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var savedJobs = await _savedJobRepository.GetSavedJobsByUserAsync(userId);
            return View(savedJobs);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleSaveJob(int jobId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            await _savedJobRepository.ToggleSaveAsync(userId, jobId);
            return Json(new { success = true });
        }
    }
}
