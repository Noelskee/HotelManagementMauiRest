using HotelMAUI.Services;

namespace HotelMAUI
{
    public partial class App : Application
    {
        public App(ApiService api)
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.MainPage(api))
            {
                BarBackgroundColor = Color.FromArgb("#064e3b"),
                BarTextColor       = Colors.White
            };
        }
    }
}
