using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WatchListApp.DTOs;
using WatchListApp.Services;

namespace WatchListApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize] // Require authentication for all endpoints
    public class ListWatchController : ControllerBase
    {
        private readonly IWatchListService _watchListService;
        private readonly IDashboardService _dashboardService;

        public ListWatchController(IWatchListService watchListService, IDashboardService dashboardService)
        {
            _watchListService = watchListService;
            _dashboardService = dashboardService;
        }

        // Dashboard endpoints
        [HttpGet("dashboard/summary/{userId}")]
        public async Task<IActionResult> GetDashboardSummary(int userId)
        {
            if (userId <= 0)
                return BadRequest("Invalid user ID");

            var summary = await _dashboardService.GetSummaryAsync(userId);
            return Ok(summary);
        }

        [HttpGet("dashboard/recent/{userId}")]
        public async Task<IActionResult> GetRecentlyAdded(int userId, [FromQuery] int count = 5)
        {
            if (userId <= 0)
                return BadRequest("Invalid user ID");

            var recentItems = await _dashboardService.GetRecentlyAddedAsync(userId, count);
            return Ok(recentItems);
        }

        // Media item CRUD endpoints
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateWatchListItemDTO dto)
        {
            if (dto == null)
                return BadRequest("Request body cannot be null");

            try
            {
                var id = await _watchListService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id }, new { id });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception)
            {
                return StatusCode(500, "An error occurred while creating the media item");
            }
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetAll(int userId)
        {
            if (userId <= 0)
                return BadRequest("User ID must be greater than 0");

            var items = await _watchListService.GetAllAsync(userId);
            return Ok(items);
        }

        [HttpGet("item/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            var item = await _watchListService.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpGet("{userId}/filter/{filter}")]
        public async Task<IActionResult> GetFiltered(int userId, string filter)
        {
            if (userId <= 0)
                return BadRequest("User ID must be greater than 0");

            if (string.IsNullOrWhiteSpace(filter))
                return BadRequest("Filter cannot be empty");

            var items = await _watchListService.GetFilteredAsync(userId, filter);
            return Ok(items);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateWatchListItemDTO dto)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            if (dto == null)
                return BadRequest("Request body cannot be null");

            var success = await _watchListService.UpdateAsync(id, dto);
            return success ? NoContent() : NotFound();
        }

        [HttpPatch("{id}/progress")]
        public async Task<IActionResult> UpdateProgress(int id, [FromBody] UpdateProgressDTO dto)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            if (dto == null)
                return BadRequest("Request body cannot be null");

            var success = await _watchListService.UpdateProgressAsync(id, dto);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("ID must be greater than 0");

            var success = await _watchListService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
