namespace ASP_NET_CoreIdentityRegistrationAuthorization04_03_26.Models
{
    public class AchievementOverviewViewModel
    {
        public List<GradeEntry> LatestGradesBySubject { get; set; } = new();
        public List<GradeEntry> GradeHistory { get; set; } = new();
    }
}
