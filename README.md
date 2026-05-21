# Internship & Job Portal System

A enterprise-grade, high-performance **Internship and Job Portal System** built using **ASP.NET Core MVC & API (C#)**, **Entity Framework Core**, **SQL Server**, and **Bootstrap 5**.

This portal implements a **3-Layer Clean Architecture** separating domain entities/DTOs, infrastructure persistence services, and web presentation controllers/views.

---

## 🏛️ Project Architecture

```mermaid
graph TD
    Web[InternshipPortal.Web] --> Infrastructure[InternshipPortal.Infrastructure]
    Web --> Core[InternshipPortal.Core]
    Infrastructure --> Core
```

1. **`InternshipPortal.Core`**: Includes domain entities (`Job`, `Company`, `ApplicationUser`, `StudentProfile`, etc.), domain Enums, Data Transfer Objects (DTOs), and repository/service interfaces.
2. **`InternshipPortal.Infrastructure`**: Includes Entity Framework Core DB context, database initializers, repository pattern implementations, custom SQL-based Job filters, and infrastructure services (Auth, File upload, Email notifier, and Dashboard stats).
3. **`InternshipPortal.Web`**: Presentation layer containing Razor Layout/Views, MVC Controllers (Home, Auth, Student, Recruiter, Admin, Notifications), and RESTful API endpoints.

---

## 🔑 Default Test Credentials

The database comes fully pre-seeded with sample skills, verified companies, active jobs, notifications, and application statuses. Use these accounts to test role-based workspaces:

* **System Administrator**:
  * **Email**: `admin@internshipportal.com`
  * **Password**: `Admin@123`
  * **Access**: Platform Dashboard, Audit Trails, User Toggle Locks, Recruiter approvals.

* **Employer / Recruiter**:
  * **Email**: `recruiter@techcorp.com`
  * **Password**: `Recruiter@123`
  * **Access**: Job openings CRUD, Candidate application evaluation, Resume review.

* **Student Profile**:
  * **Email**: `student@example.com`
  * **Password**: `Student@123`
  * **Access**: Profile & Resume PDF uploads, Job Search & bookmark save, Live application tracking.

---

## 🚀 Step-by-Step Setup Guide

### 📋 Prerequisites
* [.NET SDK 8.0 or later](https://dotnet.microsoft.com/download)
* [SQL Server (LocalDB or Docker SQL Server container)](https://www.microsoft.com/sql-server/)
* IDE: Visual Studio 2022, Rider, or VS Code.

### ⚙️ Database Configuration
Update the SQL Server connection string in `src/InternshipPortal.Web/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=InternshipPortalDb;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

### 🛠️ Execution commands

#### 1. Restore Dependencies
Run this in the root workspace folder:
```bash
dotnet restore
```

#### 2. Create Database & Apply Migrations
Generate migrations and update the SQL Server database schema:
```bash
# Add EF core migrations
dotnet ef migrations add InitialCreate --project src/InternshipPortal.Infrastructure --startup-project src/InternshipPortal.Web

# Update database
dotnet ef database update --project src/InternshipPortal.Web
```

> **Note**: Database seeding will trigger automatically when the web project starts up.

#### 3. Run the Application
Launch the dev server:
```bash
dotnet run --project src/InternshipPortal.Web
```

Once running, navigate to `https://localhost:7198` (or the console output URL) in your browser.

---

## 🎨 Premium Visual Theme Features
* **Theme Manager**: Built-in light/dark theme switcher which toggles body classes dynamically using local storage parameters.
* **Glassmorphism**: Elegant card borders, subtle drop-shadows, and blur backdrops (`backdrop-filter`).
* **Visual Status Indicators**: Color-coded badges for application review states, job types, and verification indicators.
* **Responsive Layouts**: Fully responsive tables, filters, and panels adapting to mobile or desktop screen dimensions.
