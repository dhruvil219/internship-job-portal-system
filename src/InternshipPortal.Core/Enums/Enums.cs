namespace InternshipPortal.Core.Enums
{
    public enum JobType
    {
        Internship = 0,
        FullTime = 1,
        PartTime = 2,
        Contract = 3,
        Freelance = 4
    }

    public enum ApplicationStatus
    {
        Pending = 0,
        Reviewed = 1,
        Shortlisted = 2,
        InterviewScheduled = 3,
        Accepted = 4,
        Rejected = 5,
        Withdrawn = 6
    }

    public enum NotificationType
    {
        ApplicationSubmitted = 0,
        ApplicationStatusChanged = 1,
        NewJobPosted = 2,
        ProfileViewed = 3,
        RecruiterApproved = 4,
        RecruiterRejected = 5,
        SystemAlert = 6
    }
}
