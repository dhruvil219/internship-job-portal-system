using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InternshipPortal.Core.DTOs;
using InternshipPortal.Core.Interfaces;
using InternshipPortal.Infrastructure.Data;

namespace InternshipPortal.Infrastructure.Services
{
    /// <summary>
    /// Context-aware chatbot service utilizing database queries to provide real-time
    /// job, company, skill, and application information.
    /// </summary>
    public class ChatbotService : IChatbotService
    {
        private readonly ApplicationDbContext _context;

        public ChatbotService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ChatResponseDto> GetResponseAsync(string message, string? userId = null)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return new ChatResponseDto
                {
                    Response = "I didn't catch that. Could you please type a message?",
                    Success = true
                };
            }

            var query = message.ToLower().Trim();
            string? category = null;

            try
            {
                // 1. User Application Status Queries
                if ((query.Contains("my application") || query.Contains("my status") || query.Contains("applied")) && !string.IsNullOrEmpty(userId))
                {
                    return await GetUserApplicationsResponseAsync(userId);
                }
                else if (query.Contains("my application") || query.Contains("my status") || query.Contains("applied"))
                {
                    return new ChatResponseDto
                    {
                        Response = "🔒 **Authentication Required**\n\nYou need to be logged in as a student to check your application statuses. Please log in first, and I will be happy to pull up your records!",
                        Success = true
                    };
                }

                // 2. Job / Internship Search Queries
                if (query.Contains("job") || query.Contains("internship") || query.Contains("opening") || query.Contains("position") || query.Contains("opportunities"))
                {
                    bool remoteOnly = query.Contains("remote");

                    if (query.Contains("software") || query.Contains("it") || query.Contains("developer") || query.Contains("coding"))
                        category = "Software Development";
                    else if (query.Contains("design") || query.Contains("ui") || query.Contains("ux"))
                        category = "Design";
                    else if (query.Contains("marketing") || query.Contains("sales"))
                        category = "Marketing";

                    return await GetJobsResponseAsync(remoteOnly, category);
                }

                // 3. Company Queries
                if (query.Contains("company") || query.Contains("companies") || query.Contains("employer") || query.Contains("employers"))
                {
                    return await GetCompaniesResponseAsync();
                }

                // 4. Skills Queries
                if (query.Contains("skill") || query.Contains("skills") || query.Contains("technology") || query.Contains("technologies"))
                {
                    return await GetSkillsResponseAsync();
                }

                // 5. Resume Tips
                if (query.Contains("resume") || query.Contains("cv") || query.Contains("cover letter"))
                {
                    return GetResumeTipsResponse();
                }

                // 6. Interview Prep
                if (query.Contains("interview") || query.Contains("prep") || query.Contains("preparation") || query.Contains("question"))
                {
                    return GetInterviewTipsResponse();
                }

                // 7. Salary Analytics
                if (query.Contains("salary") || query.Contains("pay") || query.Contains("compensation") || query.Contains("money"))
                {
                    return await GetSalaryStatsResponseAsync();
                }

                // 8. Help / General Portal Guide
                if (query.Contains("help") || query.Contains("guide") || query.Contains("features") || query.Contains("how to") || query.Contains("support"))
                {
                    return GetPortalGuideResponse();
                }

                // Default fallback advisor greeting
                return GetDefaultAdvisorResponse();
            }
            catch (Exception ex)
            {
                return new ChatResponseDto
                {
                    Response = $"⚠️ **Oops! An error occurred while retrieving data.**\n\nI was unable to complete your request. Technical details: {ex.Message}",
                    Success = false
                };
            }
        }

        private async Task<ChatResponseDto> GetUserApplicationsResponseAsync(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            var name = user != null ? user.FirstName : "there";

            var applications = await _context.Applications
                .Include(a => a.Job)
                .ThenInclude(j => j.Company)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppliedAt)
                .ToListAsync();

            if (!applications.Any())
            {
                return new ChatResponseDto
                {
                    Response = $"Hi **{name}**! I checked your profile but **you haven't applied to any roles yet**.\n\nReady to get started? Try asking me *'Show me available internships'* to browse through our open opportunities and start applying!",
                    Success = true
                };
            }

            var responseText = $"### 📋 Your Active Applications ({applications.Count})\n\n";
            responseText += "Hi **" + name + "**, here are your application statuses on CareerPath:\n\n";
            responseText += "| Company & Role | Applied Date | Current Status |\n";
            responseText += "| :--- | :--- | :--- |\n";

            foreach (var app in applications)
            {
                string statusBadge = app.Status.ToString() switch
                {
                    "Pending" => "⏳ **Pending**",
                    "Shortlisted" => "🎉 **Shortlisted**",
                    "Accepted" => "✅ **Accepted**",
                    "Rejected" => "❌ **Rejected**",
                    _ => $"**{app.Status}**"
                };

                responseText += $"| **{app.Job.Company.Name}**<br>_{app.Job.Title}_ | {app.AppliedAt:MMM dd, yyyy} | {statusBadge} |\n";
            }

            responseText += "\n> [!TIP]\n";
            responseText += "> Keep your profile updated and upload your latest resume to give recruiters the best impression. If you are shortlisted, the recruiter will reach out directly through email.";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private async Task<ChatResponseDto> GetJobsResponseAsync(bool remoteOnly, string? category)
        {
            var jobsQuery = _context.Jobs
                .Include(j => j.Company)
                .Where(j => j.IsActive && j.Company.IsApproved);

            if (remoteOnly)
            {
                jobsQuery = jobsQuery.Where(j => j.IsRemote);
            }

            if (!string.IsNullOrEmpty(category))
            {
                jobsQuery = jobsQuery.Where(j => j.Category == category);
            }

            var jobs = await jobsQuery
                .OrderByDescending(j => j.CreatedAt)
                .Take(5)
                .ToListAsync();

            if (!jobs.Any())
            {
                string criteria = remoteOnly ? "remote " : "";
                if (!string.IsNullOrEmpty(category)) criteria += $"{category} ";
                return new ChatResponseDto
                {
                    Response = $"🔍 **No active {criteria}openings were found** matching your query.\n\nHowever, new roles are added frequently! You can browse the entire job catalog under [Browse Jobs](/Jobs) or check back later.",
                    Success = true
                };
            }

            var responseText = $"### 🚀 Featured Opportunities ({jobs.Count})\n\n";
            responseText += "Here are the latest matching internships and jobs on CareerPath:\n\n";

            foreach (var job in jobs)
            {
                string workType = job.IsRemote ? "💻 Remote" : $"📍 {job.Location}";
                string salaryInfo = job.MaxSalary > 0 
                    ? $"${job.MinSalary:N0} - ${job.MaxSalary:N0} / {job.SalaryPeriod}"
                    : "Unpaid / Academic Credit";

                responseText += $"* **[{job.Title}](/Jobs/Details/{job.Id})** at **{job.Company.Name}**\n";
                responseText += $"  - {workType} | {job.JobType} | {salaryInfo}\n";
                responseText += $"  - Category: _{job.Category}_ | Duration: _{job.Duration}_\n\n";
            }

            responseText += "[👉 View All Opportunities](/Jobs)\n\n";
            responseText += "> [!NOTE]\n";
            responseText += "> Click on any job title to open its full details page, see specific responsibilities and core requirements, and apply directly.";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private async Task<ChatResponseDto> GetCompaniesResponseAsync()
        {
            var companies = await _context.Companies
                .Where(c => c.IsApproved)
                .Take(5)
                .ToListAsync();

            if (!companies.Any())
            {
                return new ChatResponseDto
                {
                    Response = "🏢 **No registered companies** found in the database currently.",
                    Success = true
                };
            }

            var responseText = "### 🏢 Active Employers on CareerPath\n\n";
            responseText += "Here are some of the approved, hiring organizations looking for talent:\n\n";

            foreach (var company in companies)
            {
                string sizeStr = !string.IsNullOrEmpty(company.CompanySize) ? $"{company.CompanySize}" : "N/A size";
                responseText += $"* **{company.Name}** ({company.Industry})\n";
                responseText += $"  - 📍 {company.Location} | 👥 {sizeStr}\n";
                if (!string.IsNullOrEmpty(company.Website))
                {
                    responseText += $"  - 🌐 [Visit Website]({company.Website})\n";
                }
                responseText += "\n";
            }

            responseText += "> [!TIP]\n";
            responseText += "> Recruiters from these companies review student profiles daily. Make sure to list your correct skills so they can find you via search!";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private async Task<ChatResponseDto> GetSkillsResponseAsync()
        {
            var skills = await _context.Skills
                .Where(s => s.IsActive)
                .Take(12)
                .ToListAsync();

            if (!skills.Any())
            {
                return new ChatResponseDto
                {
                    Response = "📊 **No registered skills** found in the database currently.",
                    Success = true
                };
            }

            var responseText = "### 🛠️ In-Demand Technologies & Skills\n\n";
            responseText += "Adding the correct skills to your profile makes you **up to 5x more discoverable** to hiring managers. Here are the core skills in our registry:\n\n";

            // Group by category if possible
            var grouped = skills.GroupBy(s => s.Category);
            foreach (var group in grouped)
            {
                var skillNames = string.Join(", ", group.Select(s => $"**{s.Name}**"));
                responseText += $"* **{group.Key}**: {skillNames}\n";
            }

            responseText += "\n💡 **How to add these skills:**\n";
            responseText += "Go to your **Student Dashboard**, click **Edit Profile**, and select your matching tech stacks from the skill dropdown list.";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private ChatResponseDto GetResumeTipsResponse()
        {
            var responseText = "### 📄 AI Resume Formatting Guide\n\n" +
                               "A stellar resume is your passport to getting shortlisted. Follow these guidelines to optimize your resume for applicant tracking systems (ATS):\n\n" +
                               "1. **Keep it to One Page**: Recruiters spend an average of 6 seconds per resume. Keep it dense and highly focused.\n" +
                               "2. **Use the STAR Method for bullet points**:\n" +
                               "   - **S**ituation: Set the context.\n" +
                               "   - **T**ask: What was required?\n" +
                               "   - **A**ction: What *you* did (use strong action verbs: *Implemented, Developed, Led*).\n" +
                               "   - **R**esult: Quantify the outcome (e.g., *'boosted page load speed by 30%'*).\n" +
                               "3. **Clear Sections**:\n" +
                               "   - **Education**: Degree, University, GPA (if > 3.5), Graduation Year.\n" +
                               "   - **Technical Skills**: Programming languages, frameworks, developer tools.\n" +
                               "   - **Projects**: Link your GitHub repositories and briefly describe your role.\n" +
                               "   - **Work Experience**: Internships or volunteer work.\n\n" +
                               "💡 **Tailor Your Resume**:\n" +
                               "Always look at the **Core Skills** in the Internship Details and ensure those keywords appear naturally in your uploaded resume.";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private ChatResponseDto GetInterviewTipsResponse()
        {
            var responseText = "### 🎤 Acers Guide to Internship Interviews\n\n" +
                               "Preparation is the key to conquering interview anxiety. Follow this checklist:\n\n" +
                               "#### 🧠 1. Behavioral Round (Cultural Fit)\n" +
                               "- Prepare 3-4 stories of times you faced a challenge, solved a conflict, or worked in a team.\n" +
                               "- Practice the **STAR** structure (Situation, Task, Action, Result) to keep answers under 2 minutes.\n\n" +
                               "#### 💻 2. Technical Round (Problem Solving)\n" +
                               "- Be ready to explain any projects listed on your profile.\n" +
                               "- For coding interviews, talk through your thought process *before* writing code. Communicating how you think is often more important than the final syntax.\n\n" +
                               "#### 💬 3. Questions to Ask the Interviewer\n" +
                               "Always ask 1 or 2 thoughtful questions at the end to show interest:\n" +
                               "- *'What does a successful day look like for an intern in this role?'*\n" +
                               "- *'What is the team's current focus or biggest technical hurdle?'*";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private async Task<ChatResponseDto> GetSalaryStatsResponseAsync()
        {
            var jobs = await _context.Jobs
                .Where(j => j.IsActive && j.MaxSalary != null && j.MaxSalary > 0)
                .ToListAsync();

            if (!jobs.Any())
            {
                return new ChatResponseDto
                {
                    Response = "📊 **Compensation Overview**\n\nCurrently, many opportunities on our platform provide invaluable hands-on academic credit, networking, and industry experience. Detailed salary statistics will become available as more paid listings are posted.",
                    Success = true
                };
            }

            var avgMin = jobs.Average(j => j.MinSalary);
            var avgMax = jobs.Average(j => j.MaxSalary);

            var responseText = "### 💸 Compensation & Salary Analytics\n\n" +
                               $"Based on active paid postings on CareerPath, here are the average ranges:\n\n" +
                               $"* **Average Starting Salary**: ${avgMin:N2} / month\n" +
                               $"* **Average Maximum Salary**: ${avgMax:N2} / month\n\n" +
                               "Opportunities are categorized into:\n" +
                               "- **Monthly Stipend**: Structured cash payouts (common in Software/Marketing roles).\n" +
                               "- **Unpaid/Academic Credit**: Outstanding for building portfolio projects and fulfilling graduation requirements.\n\n" +
                               "> Check individual role descriptions for fully specified benefits including healthcare, remote stipends, and full-time conversion offers.";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private ChatResponseDto GetPortalGuideResponse()
        {
            var responseText = "### 🗺️ CareerPath Platform Guide\n\n" +
                               "Welcome to the portal! Here is a guide depending on your user role:\n\n" +
                               "* **👨‍🎓 Students**:\n" +
                               "  - **Search**: Click [Browse Jobs](/Jobs) to filter internships by type, location, or remote status.\n" +
                               "  - **Track**: View your applications under your personal student dashboard.\n" +
                               "  - **Profile**: Fill out your academic details, skills, and upload a PDF resume so employers can view it.\n\n" +
                               "* **🏢 Recruiters**:\n" +
                               "  - **Post Roles**: Click *Post a Job* to list new roles with details and required technologies.\n" +
                               "  - **Manage**: View applications, review candidate profiles/resumes, and update statuses (e.g., Shortlisted).\n\n" +
                               "* **🛡️ Administrators**:\n" +
                               "  - **Dashboard**: Access complete statistics on users, applications, and logs.\n" +
                               "  - **Approve**: Verify new employer registrations to maintain platform quality.";

            return new ChatResponseDto { Response = responseText, Success = true };
        }

        private ChatResponseDto GetDefaultAdvisorResponse()
        {
            var responseText = "### 🤖 Welcome to CareerPath AI Advisor!\n\n" +
                               "I am your dedicated virtual career counselor. I have real-time access to the platform and can help you with anything you need. \n\n" +
                               "**Here are some things you can ask me:**\n" +
                               "- 🔍 *'Show me remote software developer jobs'* (Search active postings)\n" +
                               "- 🏢 *'Which companies are hiring?'* (Browse employer registries)\n" +
                               "- 📊 *'What is the status of my applications?'* (Real-time student stats)\n" +
                               "- 🛠️ *'What tech stacks/skills are in-demand?'* (Platform skills check)\n" +
                               "- 📄 *'Give me resume formatting tips'* (ATS alignment guides)\n" +
                               "- 💸 *'What is the average salary?'* (Compensation analytics)\n\n" +
                               "Feel free to ask a question, or use the quick suggestions below to start chatting! 👇";

            return new ChatResponseDto { Response = responseText, Success = true };
        }
    }
}
