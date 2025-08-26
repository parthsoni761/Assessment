namespace WatchListApp.DTOs
{
    public class DashboardSummaryDTO
    {
        public int Total { get; set; }
        public int Watching { get; set; }
        public int Completed { get; set; }
        public int Unwatched { get; set; }
        public int Favorites { get; set; }
    }
}
