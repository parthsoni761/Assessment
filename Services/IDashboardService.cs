using WatchListApp.DTOs;

namespace WatchListApp.Services
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDTO> GetSummaryAsync(int userId);
        Task<List<WatchListItemDTO>> GetRecentlyAddedAsync(int userId, int count = 5);
    }
}