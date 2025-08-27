namespace WatchListApp.Models
{
    public class ShowDetail
    {
        public int Id { get; set; }
        public int WatchListItemId { get; set; }
        public int TotalEpisodes { get; set; }
        public int CompletedEpisodes { get; set; } = 0;

        // Navigation property
        public WatchListItem WatchListItem { get; set; } = null!;
    }

}
