namespace WatchListApp.DTOs
{
    public class CreateWatchListItemDTO
    {
        public int UserId { get; set; }
        public string Title { get; set; } = null!;
        public string MediaType { get; set; } = "Movie";
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = null!;
        public int Rating { get; set; }
        public string Status { get; set; } = "Unwatched";
        public bool IsFavorite { get; set; } = false;
        public ShowDetailDTO? ShowDetail { get; set; }
    }

    public class ShowDetailDTO
    {
        public int TotalEpisodes { get; set; }
        public int CompletedEpisodes { get; set; } = 0;
    }
}
