namespace WatchListApp.DTOs
{
    public class UpdateWatchListItemDTO
    {
        public string? Title { get; set; }
        public string? Status { get; set; }
        public int? Rating { get; set; }
        public bool? IsFavorite { get; set; }
    }

}
