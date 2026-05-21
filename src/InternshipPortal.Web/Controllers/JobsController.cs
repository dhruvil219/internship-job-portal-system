using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Interfaces;

namespace InternshipPortal.Web.Controllers
{
    /// <summary>
    /// Public job browsing, searching, and filtering.
    /// </summary>
    public class JobsController : Controller
    {
        private readonly IJobRepository _jobRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly ISavedJobRepository _savedJobRepository;
        private readonly IApplicationRepository _applicationRepository;

        public JobsController(
            IJobRepository jobRepository,
            ISkillRepository skillRepository,
            ISavedJobRepository savedJobRepository,
            IApplicationRepository applicationRepository)
        {
            _jobRepository = jobRepository;
            _skillRepository = skillRepository;
            _savedJobRepository = savedJobRepository;
            _applicationRepository = applicationRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Index(JobFilterDto filter)
        {
            var result = await _jobRepository.GetJobsAsync(filter);
            ViewBag.Skills = await _skillRepository.GetActiveSkillsAsync();
            ViewBag.Filter = filter;

            // Check saved/applied status for logged-in users
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                var savedJobIds = (await _savedJobRepository.GetSavedJobsByUserAsync(userId))
                    .Select(sj => sj.JobId).ToHashSet();
                ViewBag.SavedJobIds = savedJobIds;
            }

            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var job = await _jobRepository.GetJobWithDetailsAsync(id);
            if (job == null) return NotFound();

            await _jobRepository.IncrementViewCountAsync(id);

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                ViewBag.HasApplied = await _applicationRepository.HasUserAppliedAsync(userId, id);
                ViewBag.IsSaved = await _savedJobRepository.IsJobSavedAsync(userId, id);
            }

            return View(job);
        }
    }
}
