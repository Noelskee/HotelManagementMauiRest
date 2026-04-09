using HotelMAUI.Models;
using HotelMAUI.Services;
using System.Collections.ObjectModel;

namespace HotelMAUI.Views
{
    public partial class MainPage : ContentPage
    {
        private readonly ApiService _api;
        private readonly ObservableCollection<Room> _rooms = new();
        private readonly ObservableCollection<Room> _trash = new();
        private bool _showTrash = false;
        private string _activeFilter = "All";

        public MainPage(ApiService api)
        {
            InitializeComponent();
            _api = api;
            RoomsCollection.ItemsSource = _rooms;
            TrashCollection.ItemsSource = _trash;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadData();
        }

        private async Task LoadData()
        {
            LoadingOverlay.IsVisible = true;
            try
            {
                var allRooms = await _api.GetRoomsAsync();
                var deleted  = await _api.GetDeletedRoomsAsync();

                var filtered = _activeFilter == "All"
                    ? allRooms
                    : allRooms.Where(r => r.Status == _activeFilter).ToList();

                var q = SearchEntry.Text?.ToLower().Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(q))
                    filtered = filtered.Where(r =>
                        r.RoomNumber.ToLower().Contains(q) ||
                        r.Type.ToLower().Contains(q) ||
                        r.Status.ToLower().Contains(q) ||
                        r.Description.ToLower().Contains(q)).ToList();

                _rooms.Clear();
                foreach (var r in filtered) _rooms.Add(r);

                _trash.Clear();
                foreach (var r in deleted) _trash.Add(r);

                LblAvailable.Text   = allRooms.Count(r => r.Status == "Available").ToString();
                LblOccupied.Text    = allRooms.Count(r => r.Status == "Occupied").ToString();
                LblMaintenance.Text = allRooms.Count(r => r.Status == "Maintenance").ToString();
                LblTotal.Text       = allRooms.Count.ToString();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Connection Error",
                    $"Could not reach the server.\n{ex.Message}", "OK");
            }
            finally
            {
                LoadingOverlay.IsVisible = false;
            }
        }

        private async void OnSearchChanged(object sender, TextChangedEventArgs e)
            => await LoadData();

        private async void OnFilterAll(object s, EventArgs e)
        { _showTrash = false; _activeFilter = "All"; ShowActiveView(); await LoadData(); }
        private async void OnFilterAvailable(object s, EventArgs e)
        { _showTrash = false; _activeFilter = "Available"; ShowActiveView(); await LoadData(); }
        private async void OnFilterOccupied(object s, EventArgs e)
        { _showTrash = false; _activeFilter = "Occupied"; ShowActiveView(); await LoadData(); }
        private async void OnFilterReserved(object s, EventArgs e)
        { _showTrash = false; _activeFilter = "Reserved"; ShowActiveView(); await LoadData(); }
        private async void OnFilterMaintenance(object s, EventArgs e)
        { _showTrash = false; _activeFilter = "Maintenance"; ShowActiveView(); await LoadData(); }
        private async void OnFilterCleaning(object s, EventArgs e)
        { _showTrash = false; _activeFilter = "Cleaning"; ShowActiveView(); await LoadData(); }

        private async void OnTrashToggle(object sender, EventArgs e)
        {
            _showTrash = !_showTrash;
            TrashToggleBtn.Text = _showTrash ? "📋 Rooms" : "🗑️ Trash";
            if (_showTrash) ShowTrashView(); else ShowActiveView();
            await LoadData();
        }

        private void ShowActiveView() { RoomsCollection.IsVisible = true; TrashSection.IsVisible = false; }
        private void ShowTrashView()  { RoomsCollection.IsVisible = false; TrashSection.IsVisible = true; }

        // CREATE
        private async void OnAddClicked(object sender, EventArgs e)
            => await Navigation.PushAsync(new RoomFormPage(_api, null));

        // UPDATE
        private async void OnEditClicked(object sender, EventArgs e)
        {
            if (sender is Button { CommandParameter: Room room })
                await Navigation.PushAsync(new RoomFormPage(_api, room));
        }

        // SOFT DELETE
        private async void OnSoftDeleteClicked(object sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: Room room }) return;
            bool ok = await DisplayAlert("Move to Trash",
                $"Move Room {room.RoomNumber} to trash?\nYou can restore it later.",
                "Move to Trash", "Cancel");
            if (!ok) return;
            var (success, message) = await _api.SoftDeleteAsync(room.RoomId);
            if (success) await LoadData();
            else await DisplayAlert("Error", message, "OK");
        }

        // RESTORE
        private async void OnRestoreClicked(object sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: Room room }) return;
            var (success, message) = await _api.RestoreAsync(room.RoomId);
            if (success) { await LoadData(); await DisplayAlert("Restored", $"Room {room.RoomNumber} restored.", "OK"); }
            else await DisplayAlert("Error", message, "OK");
        }

        // HARD DELETE
        private async void OnHardDeleteClicked(object sender, EventArgs e)
        {
            if (sender is not Button { CommandParameter: Room room }) return;
            bool ok = await DisplayAlert("⚠️ Permanent Delete",
                $"Delete Room {room.RoomNumber} FOREVER?\nThis CANNOT be undone.",
                "Delete Forever", "Cancel");
            if (!ok) return;
            var (success, message) = await _api.HardDeleteAsync(room.RoomId);
            if (success) await LoadData();
            else await DisplayAlert("Error", message, "OK");
        }
    }
}
