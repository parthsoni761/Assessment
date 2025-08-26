namespace WatchListApp.Models
{
    public class WatchListItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = null!;
        public string MediaType { get; set; } = null!; // "Movie" or "Show"
        public int ReleaseYear { get; set; }
        public string Genre { get; set; } = null!;
        public int Rating { get; set; } // 1-10
        public string Status { get; set; } = "Unwatched"; // "Unwatched", "Watching", "Completed"
        public bool IsFavorite { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public User User { get; set; } = null!;
        public ShowDetail? ShowDetail { get; set; }
    }
}
