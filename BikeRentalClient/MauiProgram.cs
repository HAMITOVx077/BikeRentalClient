using Microsoft.Extensions.Logging;
using BikeRentalClient.Services;
using BikeRentalClient.ViewModels;
using BikeRentalClient.Views;

namespace BikeRentalClient
{
    public static class MauiProgram
    {
        public static IServiceProvider Services { get; private set; }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            //настройка HttpClient
            builder.Services.AddHttpClient<IApiService, ApiService>(client =>
            {
                string baseUrl = DeviceInfo.Platform == DevicePlatform.Android
                    ? "http://10.0.2.2:7225/"
                    : "https://localhost:7225/";

                client.BaseAddress = new Uri(baseUrl);
            });

            //регистрация остальных сервисов (без ApiService, он уже выше)
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IBikeService, BikeService>();
            builder.Services.AddSingleton<IRentalService, RentalService>();

            //регистрация ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<BikesViewModel>();
            builder.Services.AddTransient<RentalsViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<AdminViewModel>();

            //регистрация Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<BikesPage>();
            builder.Services.AddTransient<RentalsPage>();
            builder.Services.AddTransient<ProfilePage>();
            builder.Services.AddTransient<AdminPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            var app = builder.Build();
            Services = app.Services;
            return app;
        }
    }
}