using HotelMAUI.Services;
using HotelMAUI.Views;

namespace HotelMAUI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>()
                   .ConfigureFonts(fonts =>
                   {
                       fonts.AddFont("OpenSans-Regular.ttf",   "OpenSansRegular");
                       fonts.AddFont("OpenSans-Semibold.ttf",  "OpenSansSemibold");
                   });

            // Register ApiService (replaces RoomDatabase / SQLite)
            builder.Services.AddSingleton<ApiService>();

            // Register MainPage as transient (gets ApiService injected)
            builder.Services.AddTransient<MainPage>();

            return builder.Build();
        }
    }
}
