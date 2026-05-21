using Microsoft.AspNetCore.Mvc;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Interfaces;

namespace InternshipPortal.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobsApiController : ControllerBase
    {
        private readonly IJobRepository _jobRepository;
        private readonly ISkillRepository _skillRepository;

        public JobsApiController(IJobRepository jobRepository, ISkillRepository skillRepository)
        {
            _jobRepository = jobRepository;
            _skillRepository = skillRepository;
        }

        /// <summary>
        /// GET: api/JobsApi
        /// Search and filter jobs using query params.
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PaginatedResult<JobDto>>>> GetJobs([FromQuery] JobFilterDto filter)
        {
            try
            {
                var result = await _jobRepository.GetJobsAsync(filter);
                
                var itemsDto = result.Items.Select(j => new JobDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    Description = j.Description,
                    Requirements = j.Requirements,
                    Responsibilities = j.Responsibilities,
                    JobType = j.JobType,
                    Category = j.Category,
                    Location = j.Location,
                    IsRemote = j.IsRemote,
                    MinSalary = j.MinSalary,
                    MaxSalary = j.MaxSalary,
                    SalaryPeriod = j.SalaryPeriod,
                    ExperienceLevel = j.ExperienceLevel,
                    Duration = j.Duration,
                    ApplicationDeadline = j.ApplicationDeadline,
                    MaxApplicants = j.MaxApplicants,
                    CompanyName = j.Company.Name,
                    CompanyLogo = j.Company.LogoUrl,
                    CreatedAt = j.CreatedAt,
                    Skills = j.JobSkills.Select(js => js.Skill.Name).ToList()
                }).ToList();

                var paginatedDto = new PaginatedResult<JobDto>
                {
                    Items = itemsDto,
                    TotalCount = result.TotalCount,
                    Page = result.Page,
                    PageSize = result.PageSize
                };

                return Ok(ApiResponse<PaginatedResult<JobDto>>.Ok(paginatedDto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail("An error occurred while fetching jobs: " + ex.Message));
            }
        }

        /// <summary>
        /// GET: api/JobsApi/{id}
        /// Get details of a single job.
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<JobDto>>> GetJob(int id)
        {
            try
            {
                var job = await _jobRepository.GetJobWithDetailsAsync(id);
                if (job == null) return NotFound(ApiResponse<object>.Fail("Job not found"));

                var dto = new JobDto
                {
                    Id = job.Id,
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
                    CompanyName = job.Company.Name,
                    CompanyLogo = job.Company.LogoUrl,
                    CreatedAt = job.CreatedAt,
                    Skills = job.JobSkills.Select(js => js.Skill.Name).ToList(),
                    ApplicationCount = job.Applications.Count,
                    ViewCount = job.ViewCount
                };

                return Ok(ApiResponse<JobDto>.Ok(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail("An error occurred while retrieving job details: " + ex.Message));
            }
        }

        /// <summary>
        /// GET: api/JobsApi/skills
        /// Get or search active skills list.
        /// </summary>
        [HttpGet("skills")]
        public async Task<ActionResult<ApiResponse<IEnumerable<SkillDto>>>> GetSkills([FromQuery] string? q)
        {
            try
            {
                var skills = string.IsNullOrEmpty(q) 
                    ? await _skillRepository.GetActiveSkillsAsync()
                    : await _skillRepository.SearchSkillsAsync(q);

                var dto = skills.Select(s => new SkillDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Category = s.Category
                });

                return Ok(ApiResponse<IEnumerable<SkillDto>>.Ok(dto));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<object>.Fail("An error occurred: " + ex.Message));
            }
        }
    }

    public class SkillDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Category { get; set; }
    }
}
