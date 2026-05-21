using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using InternshipPortal.Core.Entities;
using InternshipPortal.Core.Enums;

namespace InternshipPortal.Infrastructure.Data
{
    /// <summary>
    /// Seeds initial data: roles, admin user, sample skills, 
    /// sample companies, jobs, and student profiles.
    /// </summary>
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is created
            await context.Database.MigrateAsync();

            // Seed Roles
            string[] roles = { "Admin", "Recruiter", "Student" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Seed Admin User
            if (await userManager.FindByEmailAsync("admin@internshipportal.com") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@internshipportal.com",
                    Email = "admin@internshipportal.com",
                    FirstName = "System",
                    LastName = "Admin",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(admin, "Admin@123");
                await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Seed Skills
            if (!await context.Skills.AnyAsync())
            {
                var skills = new List<Skill>
                {
                    new() { Name = "C#", Category = "Programming" },
                    new() { Name = "ASP.NET Core", Category = "Framework" },
                    new() { Name = "JavaScript", Category = "Programming" },
                    new() { Name = "React", Category = "Framework" },
                    new() { Name = "Angular", Category = "Framework" },
                    new() { Name = "Python", Category = "Programming" },
                    new() { Name = "Java", Category = "Programming" },
                    new() { Name = "SQL Server", Category = "Database" },
                    new() { Name = "MongoDB", Category = "Database" },
                    new() { Name = "PostgreSQL", Category = "Database" },
                    new() { Name = "HTML/CSS", Category = "Web" },
                    new() { Name = "TypeScript", Category = "Programming" },
                    new() { Name = "Node.js", Category = "Framework" },
                    new() { Name = "Docker", Category = "DevOps" },
                    new() { Name = "Azure", Category = "Cloud" },
                    new() { Name = "AWS", Category = "Cloud" },
                    new() { Name = "Git", Category = "Tools" },
                    new() { Name = "REST API", Category = "Architecture" },
                    new() { Name = "Entity Framework", Category = "ORM" },
                    new() { Name = "Machine Learning", Category = "AI" },
                    new() { Name = "Data Science", Category = "AI" },
                    new() { Name = "Flutter", Category = "Mobile" },
                    new() { Name = "React Native", Category = "Mobile" },
                    new() { Name = "Swift", Category = "Mobile" },
                    new() { Name = "Figma", Category = "Design" },
                    new() { Name = "UI/UX Design", Category = "Design" },
                    new() { Name = "Power BI", Category = "Analytics" },
                    new() { Name = "Tableau", Category = "Analytics" },
                    new() { Name = "Linux", Category = "OS" },
                    new() { Name = "Kubernetes", Category = "DevOps" }
                };
                await context.Skills.AddRangeAsync(skills);
                await context.SaveChangesAsync();
            }

            // Seed Sample Recruiter + Company
            if (!await context.Companies.AnyAsync())
            {
                var recruiter1 = new ApplicationUser
                {
                    UserName = "recruiter@techcorp.com",
                    Email = "recruiter@techcorp.com",
                    FirstName = "Priya",
                    LastName = "Sharma",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(recruiter1, "Recruiter@123");
                await userManager.AddToRoleAsync(recruiter1, "Recruiter");

                var company1 = new Company
                {
                    UserId = recruiter1.Id,
                    Name = "TechCorp Solutions",
                    Description = "Leading software development company specializing in enterprise solutions, cloud computing, and digital transformation. We help businesses modernize their technology stack.",
                    Industry = "Information Technology",
                    Website = "https://techcorp.example.com",
                    Location = "Bangalore, India",
                    CompanySize = "501-1000",
                    FoundedYear = "2015",
                    IsApproved = true,
                    IsActive = true
                };
                context.Companies.Add(company1);
                await context.SaveChangesAsync();

                var recruiter2 = new ApplicationUser
                {
                    UserName = "hr@innovateai.com",
                    Email = "hr@innovateai.com",
                    FirstName = "Rahul",
                    LastName = "Patel",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(recruiter2, "Recruiter@123");
                await userManager.AddToRoleAsync(recruiter2, "Recruiter");

                var company2 = new Company
                {
                    UserId = recruiter2.Id,
                    Name = "InnovateAI Labs",
                    Description = "AI-first company building cutting-edge machine learning solutions for healthcare, finance, and retail. Join us to work on problems that matter.",
                    Industry = "Artificial Intelligence",
                    Website = "https://innovateai.example.com",
                    Location = "Hyderabad, India",
                    CompanySize = "51-200",
                    FoundedYear = "2019",
                    IsApproved = true,
                    IsActive = true
                };
                context.Companies.Add(company2);
                await context.SaveChangesAsync();

                var recruiter3 = new ApplicationUser
                {
                    UserName = "careers@cloudnine.com",
                    Email = "careers@cloudnine.com",
                    FirstName = "Anita",
                    LastName = "Desai",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(recruiter3, "Recruiter@123");
                await userManager.AddToRoleAsync(recruiter3, "Recruiter");

                var company3 = new Company
                {
                    UserId = recruiter3.Id,
                    Name = "CloudNine Technologies",
                    Description = "Cloud infrastructure and DevOps consultancy helping startups and enterprises scale their applications globally with modern cloud-native architectures.",
                    Industry = "Cloud Computing",
                    Website = "https://cloudnine.example.com",
                    Location = "Pune, India",
                    CompanySize = "201-500",
                    FoundedYear = "2017",
                    IsApproved = false,  // Pending approval
                    IsActive = true
                };
                context.Companies.Add(company3);
                await context.SaveChangesAsync();

                // Seed Jobs
                var skills = await context.Skills.ToListAsync();
                var csharp = skills.First(s => s.Name == "C#");
                var aspnet = skills.First(s => s.Name == "ASP.NET Core");
                var js = skills.First(s => s.Name == "JavaScript");
                var react = skills.First(s => s.Name == "React");
                var python = skills.First(s => s.Name == "Python");
                var sql = skills.First(s => s.Name == "SQL Server");
                var docker = skills.First(s => s.Name == "Docker");
                var azure = skills.First(s => s.Name == "Azure");
                var ml = skills.First(s => s.Name == "Machine Learning");
                var ef = skills.First(s => s.Name == "Entity Framework");
                var git = skills.First(s => s.Name == "Git");
                var node = skills.First(s => s.Name == "Node.js");
                var ts = skills.First(s => s.Name == "TypeScript");

                var jobs = new List<Job>
                {
                    new()
                    {
                        CompanyId = company1.Id,
                        Title = ".NET Full Stack Developer Intern",
                        Description = "Join our engineering team as a .NET Full Stack Developer Intern. You'll work on real-world enterprise projects using ASP.NET Core, Entity Framework, and modern JavaScript frameworks. This is a hands-on role where you'll participate in code reviews, sprint planning, and deployment cycles.",
                        Requirements = "Currently pursuing B.Tech/B.E. in Computer Science or related field.\nBasic knowledge of C# and .NET framework.\nUnderstanding of HTML, CSS, and JavaScript.\nFamiliarity with SQL databases.\nGood problem-solving skills.",
                        Responsibilities = "Develop and maintain web applications using ASP.NET Core MVC.\nWrite clean, testable code following SOLID principles.\nCollaborate with senior developers on feature development.\nParticipate in daily standups and sprint retrospectives.\nWrite unit tests and documentation.",
                        JobType = JobType.Internship,
                        Category = "Software Development",
                        Location = "Bangalore, India",
                        IsRemote = false,
                        MinSalary = 15000,
                        MaxSalary = 25000,
                        SalaryPeriod = "per month",
                        ExperienceLevel = "Entry",
                        Duration = 6,
                        ApplicationDeadline = DateTime.UtcNow.AddMonths(2),
                        IsActive = true,
                        IsFeatured = true,
                        JobSkills = new List<JobSkill>
                        {
                            new() { Skill = csharp },
                            new() { Skill = aspnet },
                            new() { Skill = js },
                            new() { Skill = sql },
                            new() { Skill = ef }
                        }
                    },
                    new()
                    {
                        CompanyId = company1.Id,
                        Title = "React Frontend Developer",
                        Description = "We're looking for a talented React developer to join our frontend team. You'll be building responsive, performant user interfaces for our SaaS products used by thousands of enterprise clients worldwide.",
                        Requirements = "1+ years of experience with React.js.\nStrong understanding of JavaScript/TypeScript.\nExperience with state management (Redux/Context API).\nKnowledge of RESTful APIs.\nFamiliarity with Git version control.",
                        Responsibilities = "Build reusable UI components using React and TypeScript.\nOptimize application performance.\nIntegrate with backend REST APIs.\nMentor junior developers.\nParticipate in design reviews.",
                        JobType = JobType.FullTime,
                        Category = "Frontend Development",
                        Location = "Bangalore, India",
                        IsRemote = true,
                        MinSalary = 600000,
                        MaxSalary = 1000000,
                        SalaryPeriod = "per year",
                        ExperienceLevel = "Mid",
                        IsActive = true,
                        IsFeatured = true,
                        ApplicationDeadline = DateTime.UtcNow.AddMonths(1),
                        JobSkills = new List<JobSkill>
                        {
                            new() { Skill = react },
                            new() { Skill = js },
                            new() { Skill = ts },
                            new() { Skill = git }
                        }
                    },
                    new()
                    {
                        CompanyId = company2.Id,
                        Title = "Machine Learning Intern",
                        Description = "Exciting opportunity to work at the forefront of AI research and development. As an ML intern, you'll work with our data science team on real healthcare and fintech projects, building and deploying ML models at scale.",
                        Requirements = "Pursuing M.Tech/B.Tech in CS, Statistics, or related field.\nStrong foundation in mathematics and statistics.\nProficiency in Python and ML libraries (scikit-learn, TensorFlow, PyTorch).\nBasic understanding of deep learning concepts.\nGood communication skills.",
                        Responsibilities = "Assist in building and training ML models.\nPerform data analysis and feature engineering.\nCreate data visualizations and reports.\nContribute to research papers.\nDocument experiments and results.",
                        JobType = JobType.Internship,
                        Category = "Data Science & AI",
                        Location = "Hyderabad, India",
                        IsRemote = true,
                        MinSalary = 20000,
                        MaxSalary = 35000,
                        SalaryPeriod = "per month",
                        ExperienceLevel = "Entry",
                        Duration = 3,
                        ApplicationDeadline = DateTime.UtcNow.AddMonths(1),
                        IsActive = true,
                        IsFeatured = true,
                        JobSkills = new List<JobSkill>
                        {
                            new() { Skill = python },
                            new() { Skill = ml }
                        }
                    },
                    new()
                    {
                        CompanyId = company2.Id,
                        Title = "Backend Engineer (Python/Node.js)",
                        Description = "Join our backend team to build scalable microservices that power our AI platform. You'll design APIs, optimize database queries, and work with cloud infrastructure to handle millions of requests daily.",
                        Requirements = "2+ years backend development experience.\nProficiency in Python or Node.js.\nExperience with SQL and NoSQL databases.\nUnderstanding of microservices architecture.\nExperience with Docker and cloud platforms.",
                        Responsibilities = "Design and implement RESTful APIs.\nOptimize database queries and application performance.\nDeploy services using Docker and Kubernetes.\nWrite comprehensive tests.\nOn-call rotation for production issues.",
                        JobType = JobType.FullTime,
                        Category = "Backend Development",
                        Location = "Hyderabad, India",
                        IsRemote = false,
                        MinSalary = 800000,
                        MaxSalary = 1500000,
                        SalaryPeriod = "per year",
                        ExperienceLevel = "Mid",
                        IsActive = true,
                        ApplicationDeadline = DateTime.UtcNow.AddMonths(3),
                        JobSkills = new List<JobSkill>
                        {
                            new() { Skill = python },
                            new() { Skill = node },
                            new() { Skill = docker },
                            new() { Skill = sql }
                        }
                    },
                    new()
                    {
                        CompanyId = company1.Id,
                        Title = "DevOps Engineer Intern",
                        Description = "Learn DevOps best practices hands-on! Work with our infrastructure team to automate deployments, manage cloud resources, and implement CI/CD pipelines for enterprise applications.",
                        Requirements = "Pursuing degree in CS or related field.\nBasic knowledge of Linux.\nFamiliarity with Git.\nInterest in cloud computing and automation.\nBasic scripting skills (Bash/Python).",
                        Responsibilities = "Assist in setting up CI/CD pipelines.\nManage cloud resources on Azure/AWS.\nAutomate infrastructure using Terraform.\nMonitor application performance.\nDocument infrastructure processes.",
                        JobType = JobType.Internship,
                        Category = "DevOps",
                        Location = "Bangalore, India",
                        IsRemote = true,
                        MinSalary = 18000,
                        MaxSalary = 30000,
                        SalaryPeriod = "per month",
                        ExperienceLevel = "Entry",
                        Duration = 4,
                        ApplicationDeadline = DateTime.UtcNow.AddMonths(2),
                        IsActive = true,
                        JobSkills = new List<JobSkill>
                        {
                            new() { Skill = docker },
                            new() { Skill = azure },
                            new() { Skill = git }
                        }
                    },
                    new()
                    {
                        CompanyId = company1.Id,
                        Title = "Senior .NET Architect",
                        Description = "Lead the architecture and design of our next-generation enterprise platform. You'll define technical standards, mentor the engineering team, and drive technology decisions that impact millions of users.",
                        Requirements = "5+ years of experience with .NET ecosystem.\nStrong understanding of distributed systems.\nExperience with microservices and cloud-native architectures.\nLeadership and mentoring experience.\nExcellent communication skills.",
                        Responsibilities = "Define system architecture and technical standards.\nLead code reviews and design discussions.\nMentor junior and mid-level developers.\nEvaluate and adopt new technologies.\nCollaborate with product and business teams.",
                        JobType = JobType.FullTime,
                        Category = "Software Development",
                        Location = "Bangalore, India",
                        IsRemote = true,
                        MinSalary = 2500000,
                        MaxSalary = 4000000,
                        SalaryPeriod = "per year",
                        ExperienceLevel = "Senior",
                        IsActive = true,
                        IsFeatured = true,
                        ApplicationDeadline = DateTime.UtcNow.AddMonths(2),
                        JobSkills = new List<JobSkill>
                        {
                            new() { Skill = csharp },
                            new() { Skill = aspnet },
                            new() { Skill = azure },
                            new() { Skill = docker }
                        }
                    }
                };

                await context.Jobs.AddRangeAsync(jobs);
                await context.SaveChangesAsync();

                // Seed sample student
                var student1 = new ApplicationUser
                {
                    UserName = "student@example.com",
                    Email = "student@example.com",
                    FirstName = "Dhruvil",
                    LastName = "Shah",
                    EmailConfirmed = true,
                    IsActive = true
                };
                await userManager.CreateAsync(student1, "Student@123");
                await userManager.AddToRoleAsync(student1, "Student");

                var profile = new StudentProfile
                {
                    UserId = student1.Id,
                    Headline = "Aspiring .NET Developer | B.Tech CSE",
                    Bio = "Passionate computer science student with a keen interest in backend development, cloud computing, and building scalable web applications. Looking for internship opportunities to gain real-world experience.",
                    University = "Gujarat Technological University",
                    Degree = "B.Tech",
                    FieldOfStudy = "Computer Science & Engineering",
                    GraduationYear = 2027,
                    CGPA = 8.5m,
                    Location = "Ahmedabad, India",
                    LinkedInUrl = "https://linkedin.com/in/dhruvilshah",
                    GitHubUrl = "https://github.com/dhruvilshah",
                    StudentSkills = new List<StudentSkill>
                    {
                        new() { Skill = csharp, ProficiencyLevel = "Intermediate" },
                        new() { Skill = aspnet, ProficiencyLevel = "Beginner" },
                        new() { Skill = js, ProficiencyLevel = "Intermediate" },
                        new() { Skill = sql, ProficiencyLevel = "Intermediate" },
                        new() { Skill = git, ProficiencyLevel = "Intermediate" },
                        new() { Skill = react, ProficiencyLevel = "Beginner" }
                    }
                };
                context.StudentProfiles.Add(profile);
                await context.SaveChangesAsync();

                // Seed sample application
                var sampleJob = await context.Jobs.FirstAsync();
                var application = new Application
                {
                    UserId = student1.Id,
                    JobId = sampleJob.Id,
                    CoverLetter = "I am excited to apply for this internship opportunity. As a B.Tech student with hands-on experience in C# and ASP.NET Core, I believe I can contribute effectively to your team while learning industry best practices.",
                    Status = ApplicationStatus.Pending
                };
                context.Applications.Add(application);

                // Seed notifications
                var notifications = new List<Notification>
                {
                    new()
                    {
                        UserId = student1.Id,
                        Title = "Welcome to InternshipPortal!",
                        Message = "Your account has been created successfully. Complete your profile to start applying for jobs.",
                        Type = NotificationType.SystemAlert,
                        ActionUrl = "/Student/Profile"
                    },
                    new()
                    {
                        UserId = student1.Id,
                        Title = "Application Submitted",
                        Message = $"Your application for '{sampleJob.Title}' at TechCorp Solutions has been submitted successfully.",
                        Type = NotificationType.ApplicationSubmitted,
                        ActionUrl = "/Student/Applications"
                    }
                };
                await context.Notifications.AddRangeAsync(notifications);
                await context.SaveChangesAsync();
            }
        }
    }
}
