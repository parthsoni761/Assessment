using Microsoft.EntityFrameworkCore;
using WatchListApp.Data;
using WatchListApp.DTOs;

namespace WatchListApp.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly WatchListDbContext _context;

        public DashboardService(WatchListDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDTO> GetSummaryAsync(int userId)
        {
            var WatchListItems = await _context.WatchListItems
                .Include(m => m.ShowDetail)
                .Where(m => m.UserId == userId)
                .ToListAsync();

            var total = WatchListItems.Count;
            var watching = WatchListItems.Count(m => m.Status == "Watching");
            var completed = WatchListItems.Count(m => m.Status == "Completed");
            var unwatched = WatchListItems.Count(m => m.Status == "Unwatched");
            var favorites = WatchListItems.Count(m => m.IsFavorite);

            return new DashboardSummaryDTO
            {
                Total = total,
                Watching = watching,
                Completed = completed,
                Unwatched = unwatched,
                Favorites = favorites
            };
        }

        public async Task<List<WatchListItemDTO>> GetRecentlyAddedAsync(int userId, int count = 5)
        {
            return await _context.WatchListItems
                .Include(m => m.ShowDetail)
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.CreatedAt)
                .Take(count)
                .Select(m => new WatchListItemDTO
                {
                    Id = m.Id,
                    Title = m.Title,
                    MediaType = m.MediaType,
                    ReleaseYear = m.ReleaseYear,
                    Genre = m.Genre,
                    Rating = m.Rating,
                    Status = m.Status,
                    IsFavorite = m.IsFavorite,
                    CreatedAt = m.CreatedAt,
                    ShowDetail = m.ShowDetail != null ? new ShowDetailDTO
                    {
                        TotalEpisodes = m.ShowDetail.TotalEpisodes,
                        CompletedEpisodes = m.ShowDetail.CompletedEpisodes
                    } : null,
                    IsCompleted = m.MediaType == "Show"
                        ? m.ShowDetail != null && m.ShowDetail.CompletedEpisodes >= m.ShowDetail.TotalEpisodes
                        : m.Status == "Completed"
                })
                .ToListAsync();
        }
    }
}
