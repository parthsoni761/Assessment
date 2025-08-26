using WatchListApp.DTOs;

namespace WatchListApp.Services
{
    public interface IWatchListService
    {
        Task<int> CreateAsync(CreateWatchListItemDTO dto);
        Task<List<WatchListItemDTO>> GetAllAsync(int userId);
        Task<WatchListItemDTO?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(int id, UpdateWatchListItemDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateProgressAsync(int id, UpdateProgressDTO dto);
        Task<List<WatchListItemDTO>> GetFilteredAsync(int userId, string filter);
    }
}