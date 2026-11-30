namespace SmartCampusPortal.Models
{
    // Counts shown on the dashboard page and returned by the API
    public class DashboardSummary
    {
        public int Total { get; set; }
        public int Pending { get; set; }
        public int InProgress { get; set; }
        public int Completed { get; set; }
        public int HighPriority { get; set; }

        public int CompletionPercent
        {
            get { return Total == 0 ? 0 : (Completed * 100) / Total; }
        }
    }
}
