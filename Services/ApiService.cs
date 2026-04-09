using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using HotelMAUI.Models;

namespace HotelMAUI.Services
{
    /// <summary>
    /// REST API service that performs full CRUD on the Alemar Budgetel Hotel backend.
    /// Runs on Windows — uses localhost. Make sure the backend is running first.
    /// </summary>
    public class ApiService
    {
        // Backend must be running at this address (check launchSettings.json for the port)
        private const string BaseUrl = "http://localhost:5000";

        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _json = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiService()
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(15)
            };
            _http.DefaultRequestHeaders.Accept.Clear();
            _http.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        // ── READ ALL ─────────────────────────────────────────────────────────────────
        /// <summary>GET /api/rooms — Returns all active (non-deleted) rooms.</summary>
        public async Task<List<Room>> GetRoomsAsync()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<Room>>("/api/rooms", _json);
                return result ?? new List<Room>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ApiService] GetRoomsAsync error: {ex.Message}");
                return new List<Room>();
            }
        }

        // ── READ TRASH ───────────────────────────────────────────────────────────────
        /// <summary>GET /api/rooms/trash — Returns soft-deleted rooms.</summary>
        public async Task<List<Room>> GetDeletedRoomsAsync()
        {
            try
            {
                var result = await _http.GetFromJsonAsync<List<Room>>("/api/rooms/trash", _json);
                return result ?? new List<Room>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ApiService] GetDeletedRoomsAsync error: {ex.Message}");
                return new List<Room>();
            }
        }

        // ── CREATE ───────────────────────────────────────────────────────────────────
        /// <summary>POST /api/rooms — Creates a new room. Returns the created room.</summary>
        public async Task<(bool Success, string Message, Room? Room)> AddRoomAsync(Room room)
        {
            try
            {
                var payload = new
                {
                    roomNumber  = room.RoomNumber,
                    type        = room.Type,
                    floor       = room.Floor,
                    capacity    = room.Capacity,
                    price3Hours  = room.Price3Hours,
                    price12Hours = room.Price12Hours,
                    price24Hours = room.Price24Hours,
                    status      = room.Status,
                    description = room.Description
                };

                var response = await _http.PostAsJsonAsync("/api/rooms", payload, _json);
                var body     = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var created = JsonSerializer.Deserialize<Room>(body, _json);
                    return (true, "Room added successfully.", created);
                }

                var err = TryGetError(body);
                return (false, err, null);
            }
            catch (Exception ex)
            {
                return (false, $"Network error: {ex.Message}", null);
            }
        }

        // ── UPDATE ───────────────────────────────────────────────────────────────────
        /// <summary>PUT /api/rooms/{id} — Full update of a room.</summary>
        public async Task<(bool Success, string Message)> UpdateRoomAsync(Room room)
        {
            try
            {
                var payload = new
                {
                    roomId      = room.RoomId,
                    roomNumber  = room.RoomNumber,
                    type        = room.Type,
                    floor       = room.Floor,
                    capacity    = room.Capacity,
                    price3Hours  = room.Price3Hours,
                    price12Hours = room.Price12Hours,
                    price24Hours = room.Price24Hours,
                    status      = room.Status,
                    description = room.Description
                };

                var response = await _http.PutAsJsonAsync($"/api/rooms/{room.RoomId}", payload, _json);
                var body     = await response.Content.ReadAsStringAsync();

                return response.IsSuccessStatusCode
                    ? (true, "Room updated successfully.")
                    : (false, TryGetError(body));
            }
            catch (Exception ex)
            {
                return (false, $"Network error: {ex.Message}");
            }
        }

        // ── SOFT DELETE ──────────────────────────────────────────────────────────────
        /// <summary>DELETE /api/rooms/{id} — Soft-deletes a room (IsDeleted = true).</summary>
        public async Task<(bool Success, string Message)> SoftDeleteAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"/api/rooms/{id}");
                var body     = await response.Content.ReadAsStringAsync();

                return response.IsSuccessStatusCode
                    ? (true, "Room moved to trash.")
                    : (false, TryGetError(body));
            }
            catch (Exception ex)
            {
                return (false, $"Network error: {ex.Message}");
            }
        }

        // ── RESTORE ──────────────────────────────────────────────────────────────────
        /// <summary>PATCH /api/rooms/{id}/restore — Restores a soft-deleted room.</summary>
        public async Task<(bool Success, string Message)> RestoreAsync(int id)
        {
            try
            {
                var response = await _http.PatchAsync($"/api/rooms/{id}/restore",
                    new StringContent("", Encoding.UTF8, "application/json"));
                var body     = await response.Content.ReadAsStringAsync();

                return response.IsSuccessStatusCode
                    ? (true, "Room restored successfully.")
                    : (false, TryGetError(body));
            }
            catch (Exception ex)
            {
                return (false, $"Network error: {ex.Message}");
            }
        }

        // ── HARD DELETE ──────────────────────────────────────────────────────────────
        /// <summary>DELETE /api/rooms/{id}/permanent — Permanently deletes a room.</summary>
        public async Task<(bool Success, string Message)> HardDeleteAsync(int id)
        {
            try
            {
                var response = await _http.DeleteAsync($"/api/rooms/{id}/permanent");
                var body     = await response.Content.ReadAsStringAsync();

                return response.IsSuccessStatusCode
                    ? (true, "Room permanently deleted.")
                    : (false, TryGetError(body));
            }
            catch (Exception ex)
            {
                return (false, $"Network error: {ex.Message}");
            }
        }

        // ── Helper ───────────────────────────────────────────────────────────────────
        private static string TryGetError(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                    return msg.GetString() ?? "Unknown error.";
                if (doc.RootElement.TryGetProperty("title", out var title))
                    return title.GetString() ?? "Unknown error.";
            }
            catch { /* not JSON */ }
            return string.IsNullOrWhiteSpace(json) ? "Unknown server error." : json;
        }
    }
}
