using Microsoft.AspNetCore.Mvc;
using InternshipPortal.Core.Interfaces;

namespace InternshipPortal.Web.Controllers
{
    /// <summary>
    /// Home controller serving the landing page and public routes.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly IJobRepository _jobRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly ISkillRepository _skillRepository;

        public HomeController(
            IJobRepository jobRepository,
            ICompanyRepository companyRepository,
            ISkillRepository skillRepository)
        {
            _jobRepository = jobRepository;
            _companyRepository = companyRepository;
            _skillRepository = skillRepository;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.FeaturedJobs = await _jobRepository.GetFeaturedJobsAsync(6);
            ViewBag.RecentJobs = await _jobRepository.GetRecentJobsAsync(8);
            ViewBag.TotalJobs = await _jobRepository.CountAsync(j => j.IsActive);
            ViewBag.TotalCompanies = await _companyRepository.CountAsync(c => c.IsApproved);
            return View();
        }

        public IActionResult About() => View();
        public IActionResult Contact() => View();
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
