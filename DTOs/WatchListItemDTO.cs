namespace WatchListApp.DTOs
{
    public class WatchListItemDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string MediaType { get; set; } = null!;
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = null!;
        public int Rating { get; set; }
        public string Status { get; set; } = null!;
        public bool IsFavorite { get; set; }
        public DateTime CreatedAt { get; set; }
        public ShowDetailDTO? ShowDetail { get; set; }
        public bool IsCompleted { get; set; }
    }

}
