using HotelMAUI.Models;
using HotelMAUI.Services;

namespace HotelMAUI.Views
{
    public partial class RoomFormPage : ContentPage
    {
        private readonly ApiService _api;
        private readonly Room? _existing;

        private static readonly List<string> RoomTypes =
            new() { "Single", "Double", "Standard", "Deluxe", "SuperDeluxe", "Suite" };

        private static readonly List<string> StatusOptions =
            new() { "Available", "Occupied", "Reserved", "Maintenance", "Cleaning" };

        public RoomFormPage(ApiService api, Room? existing)
        {
            InitializeComponent();
            _api      = api;
            _existing = existing;

            bool isEdit = existing != null;
            Title            = isEdit ? "Edit Room" : "Add New Room";
            HeaderIcon.Text  = isEdit ? "✏️" : "➕";
            HeaderTitle.Text = isEdit ? $"Edit Room {existing!.RoomNumber}" : "Add New Room";
            SaveButton.Text  = isEdit ? "💾 Save Changes" : "💾 Add Room";

            TypePicker.ItemsSource   = RoomTypes;
            StatusPicker.ItemsSource = StatusOptions;
            TypePicker.SelectedIndex   = 2; // Standard
            StatusPicker.SelectedIndex = 0; // Available

            if (existing != null)
            {
                RoomNumberEntry.Text    = existing.RoomNumber;
                FloorEntry.Text         = existing.Floor.ToString();
                CapacityEntry.Text      = existing.Capacity.ToString();
                Price3Entry.Text        = existing.Price3Hours.ToString();
                Price12Entry.Text       = existing.Price12Hours.ToString();
                Price24Entry.Text       = existing.Price24Hours.ToString();
                DescriptionEditor.Text  = existing.Description;

                var ti = RoomTypes.IndexOf(existing.Type);
                if (ti >= 0) TypePicker.SelectedIndex = ti;

                var si = StatusOptions.IndexOf(existing.Status);
                if (si >= 0) StatusPicker.SelectedIndex = si;
            }
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // ── Validate ──────────────────────────────────────────
            if (string.IsNullOrWhiteSpace(RoomNumberEntry.Text))
            { ShowError("Room number is required."); return; }

            if (!decimal.TryParse(Price3Entry.Text,  out var p3)  || p3  <= 0 ||
                !decimal.TryParse(Price12Entry.Text, out var p12) || p12 <= 0 ||
                !decimal.TryParse(Price24Entry.Text, out var p24) || p24 <= 0)
            { ShowError("All prices must be valid numbers greater than 0."); return; }

            HideError();
            Loader.IsVisible  = true;
            Loader.IsRunning  = true;
            SaveButton.IsEnabled = false;

            // ── Build model ───────────────────────────────────────
            var room = new Room
            {
                RoomId      = _existing?.RoomId ?? 0,
                RoomNumber  = RoomNumberEntry.Text.Trim(),
                Floor       = int.TryParse(FloorEntry.Text,    out var fl)  ? fl  : 1,
                Capacity    = int.TryParse(CapacityEntry.Text, out var cap) ? cap : 2,
                Type        = TypePicker.SelectedItem?.ToString()   ?? "Standard",
                Status      = StatusPicker.SelectedItem?.ToString() ?? "Available",
                Price3Hours  = p3,
                Price12Hours = p12,
                Price24Hours = p24,
                Description = DescriptionEditor.Text?.Trim() ?? "",
                CreatedAt   = _existing?.CreatedAt ?? DateTime.Now,
            };

            // ── Call REST API ─────────────────────────────────────
            bool success;
            string message;

            if (_existing == null)
            {
                // CREATE  →  POST /api/rooms
                var (ok, msg, _) = await _api.AddRoomAsync(room);
                success = ok; message = msg;
            }
            else
            {
                // UPDATE  →  PUT /api/rooms/{id}
                var (ok, msg) = await _api.UpdateRoomAsync(room);
                success = ok; message = msg;
            }

            Loader.IsVisible  = false;
            Loader.IsRunning  = false;
            SaveButton.IsEnabled = true;

            if (success)
            {
                await DisplayAlert("Success",
                    _existing == null
                        ? $"✅ Room {room.RoomNumber} added successfully!"
                        : $"✅ Room {room.RoomNumber} updated successfully!",
                    "OK");
                await Navigation.PopAsync();
            }
            else
            {
                ShowError(message);
            }
        }

        private async void OnCancelClicked(object sender, EventArgs e)
            => await Navigation.PopAsync();

        private void ShowError(string message)
        {
            ErrorLabel.Text       = message;
            ErrorFrame.IsVisible  = true;
        }

        private void HideError() => ErrorFrame.IsVisible = false;
    }
}
