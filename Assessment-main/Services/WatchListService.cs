using Microsoft.EntityFrameworkCore;
using WatchListApp.Data;
using WatchListApp.DTOs;
using WatchListApp.Models;

namespace WatchListApp.Services
{
    public class WatchListService : IWatchListService
    {
        private readonly WatchListDbContext _context;

        public WatchListService(WatchListDbContext context)
        {
            _context = context;
        }

        public async Task<int> CreateAsync(CreateWatchListItemDTO dto)
        {
            // Validate user exists
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                throw new ArgumentException($"User with ID {dto.UserId} does not exist.");

            var WatchListItem = new WatchListItem
            {
                UserId = dto.UserId,
                Title = dto.Title,
                MediaType = dto.MediaType,
                ReleaseYear = dto.ReleaseYear,
                Genre = dto.Genre,
                Rating = dto.Rating,
                Status = dto.Status,
                IsFavorite = dto.IsFavorite,
                CreatedAt = DateTime.UtcNow
            };

            // Add show details if it's a TV show
            if (dto.MediaType.Equals("Show", StringComparison.OrdinalIgnoreCase) && dto.ShowDetail != null)
            {
                WatchListItem.ShowDetail = new ShowDetail
                {
                    TotalEpisodes = dto.ShowDetail.TotalEpisodes,
                    CompletedEpisodes = dto.ShowDetail.CompletedEpisodes
                };
            }

            _context.WatchListItems.Add(WatchListItem);
            await _context.SaveChangesAsync();

            return WatchListItem.Id;
        }

        public async Task<List<WatchListItemDTO>> GetAllAsync(int userId)
        {
            return await _context.WatchListItems
                .Include(m => m.ShowDetail)
                .Where(m => m.UserId == userId)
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
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<WatchListItemDTO?> GetByIdAsync(int id)
        {
            var WatchListItem = await _context.WatchListItems
                .Include(m => m.ShowDetail)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (WatchListItem == null) return null;

            return new WatchListItemDTO
            {
                Id = WatchListItem.Id,
                Title = WatchListItem.Title,
                MediaType = WatchListItem.MediaType,
                ReleaseYear = WatchListItem.ReleaseYear,
                Genre = WatchListItem.Genre,
                Rating = WatchListItem.Rating,
                Status = WatchListItem.Status,
                IsFavorite = WatchListItem.IsFavorite,
                CreatedAt = WatchListItem.CreatedAt,
                ShowDetail = WatchListItem.ShowDetail != null ? new ShowDetailDTO
                {
                    TotalEpisodes = WatchListItem.ShowDetail.TotalEpisodes,
                    CompletedEpisodes = WatchListItem.ShowDetail.CompletedEpisodes
                } : null,
                IsCompleted = WatchListItem.MediaType == "Show"
                    ? WatchListItem.ShowDetail != null && WatchListItem.ShowDetail.CompletedEpisodes >= WatchListItem.ShowDetail.TotalEpisodes
                    : WatchListItem.Status == "Completed"
            };
        }

        public async Task<bool> UpdateAsync(int id, UpdateWatchListItemDTO dto)
        {
            var WatchListItem = await _context.WatchListItems.FindAsync(id);
            if (WatchListItem == null) return false;

            if (!string.IsNullOrWhiteSpace(dto.Title))
                WatchListItem.Title = dto.Title;
            if (!string.IsNullOrWhiteSpace(dto.Status))
                WatchListItem.Status = dto.Status;
            if (dto.Rating.HasValue)
                WatchListItem.Rating = dto.Rating.Value;
            if (dto.IsFavorite.HasValue)
                WatchListItem.IsFavorite = dto.IsFavorite.Value;

            WatchListItem.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var WatchListItem = await _context.WatchListItems.FindAsync(id);
            if (WatchListItem == null) return false;

            _context.WatchListItems.Remove(WatchListItem);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateProgressAsync(int id, UpdateProgressDTO dto)
        {
            var WatchListItem = await _context.WatchListItems
                .Include(m => m.ShowDetail)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (WatchListItem == null) return false;

            if (WatchListItem.MediaType.Equals("Show", StringComparison.OrdinalIgnoreCase))
            {
                if (WatchListItem.ShowDetail == null)
                {
                    WatchListItem.ShowDetail = new ShowDetail
                    {
                        WatchListItemId = WatchListItem.Id,
                        TotalEpisodes = dto.TotalEpisodes ?? 0,
                        CompletedEpisodes = dto.CompletedEpisodes ?? 0
                    };
                }
                else
                {
                    if (dto.TotalEpisodes.HasValue)
                        WatchListItem.ShowDetail.TotalEpisodes = dto.TotalEpisodes.Value;
                    if (dto.CompletedEpisodes.HasValue)
                        WatchListItem.ShowDetail.CompletedEpisodes = dto.CompletedEpisodes.Value;
                }

                // Auto-update status based on progress
                if (WatchListItem.ShowDetail.CompletedEpisodes >= WatchListItem.ShowDetail.TotalEpisodes && WatchListItem.ShowDetail.TotalEpisodes > 0)
                {
                    WatchListItem.Status = "Completed";
                }
                else if (WatchListItem.ShowDetail.CompletedEpisodes > 0)
                {
                    WatchListItem.Status = "Watching";
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(dto.Status))
                    WatchListItem.Status = dto.Status;
            }

            WatchListItem.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<WatchListItemDTO>> GetFilteredAsync(int userId, string filter)
        {
            var query = _context.WatchListItems
                .Include(m => m.ShowDetail)
                .Where(m => m.UserId == userId);

            switch (filter.ToLower())
            {
                case "watching":
                    query = query.Where(m => m.Status == "Watching");
                    break;
                case "completed":
                    query = query.Where(m => m.Status == "Completed");
                    break;
                case "unwatched":
                    query = query.Where(m => m.Status == "Unwatched");
                    break;
                case "favorites":
                    query = query.Where(m => m.IsFavorite);
                    break;
                case "movies":
                    query = query.Where(m => m.MediaType == "Movie");
                    break;
                case "shows":
                    query = query.Where(m => m.MediaType == "Show");
                    break;
            }

            return await query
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
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }
    }
}
